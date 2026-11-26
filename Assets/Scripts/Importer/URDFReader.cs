using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using UnityEngine;

public class URDFReader : ReadFileAbstract
{
    [SerializeField]
    private STLImporter stlImporter;

    private Dictionary<string, Color> colors = new Dictionary<string, Color>();
    public Dictionary<string, Color> Colors {  get { return colors; } }

    private string _filePath;

    [SerializeField] public GameObject RotaterCanvasPrefab;
    [SerializeField] public UIContollerScript uiContoller;
    [SerializeField] public GameObject PlayerWithTCPCanvasPrefab;
    [SerializeField] public GameObject FileBrowserForMapperPrefab;

    private int _randomColorCounter = 0;
    public override void ReadFile(string file, string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".urdf",
                StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("URDFReader: File type not urdf: " + path, this);
            return;
        }

        if (!File.Exists(path))
        {
            Debug.LogError("URDFReader: File does not exist: " + path, this);
            return;
        }
        try {
            _filePath = path;
            CreateRobot(file);
        }
        catch(Exception e) {
            Debug.LogError("URDFReader exception occured: "+e.Message);
        }
    }
    public void CreateRobot(string file)
    {
        XDocument document;
        try
        {
            document = XDocument.Parse(file);
        }
        catch (Exception exception)
        {
            throw new Exception("The URDF content is not valid XML.", exception);
        }

        XElement robotElement = document.Element("robot");
        if (robotElement == null)
            throw new Exception("The URDF document does not contain a robot element.");
        var root = CreateRootObject(GetAttribute(robotElement, "robot", "name"));

        var materials = GetElements(robotElement, "material");

        CreateColors(materials);
                
        var linkElements = GetElements(robotElement, "link");

        var jointElements = GetElements(robotElement, "joint");

        var (childParentPairs, linkJointPairs) = GetChildParentsAndLinkJoints(jointElements, linkElements);

        var createdLinks = new Dictionary<string, GameObject>();

        // First create links wo parent
        var parentsOnly = GetNotChild(linkElements, childParentPairs);
        foreach(var parent in parentsOnly)
        {
            var newParentOnlyPart = CreatePart(parent, root, jointElements, linkElements, linkJointPairs);
            createdLinks.Add(parent, newParentOnlyPart);
        }

        // Iterate until there is an uncreated child 
        while(childParentPairs.Count > 0)
        {

            string removed = null;
            foreach(var (childName,parentName) in childParentPairs)
            {
                //If there is a child that parent is already created create the child
                if (createdLinks.ContainsKey(parentName))
                {
                    var newPart = CreatePart(childName, createdLinks[parentName], jointElements, linkElements, linkJointPairs);
                    createdLinks.Add(childName, newPart);
                    removed = childName;
                    break;
                }
            }
            //Then remove it from the pair list
            if (!string.IsNullOrWhiteSpace(removed))
            {
                childParentPairs.Remove(removed);
            }
            else
            {
                throw new Exception("Element(s) remaind that cannot be created without created parent");
            }
        }

        var rotateUI = GameObject.Instantiate(RotaterCanvasPrefab);
        var uiScript = rotateUI.GetComponent<RobotRotationUIScript>();
        if (uiScript != null)
        {
            uiScript.robotBase = root;
        }
        var uiCanvas = rotateUI.GetComponent<Canvas>();
        if (uiCanvas != null)
        {
            uiContoller.AddManagedUI(uiCanvas);
        }

        Debug.Log("Robot succesfully built: "+root.name);
    }


    private Dictionary<string, XElement> GetElements(XElement root, string elementType)
    {
        var elements = new Dictionary<string, XElement>();

        foreach (XElement element in root.Elements(elementType))
        {
            string elementName = GetAttribute(element, elementType, "name");
            if (elements.ContainsKey(elementName))
                throw new Exception("The URDF contains duplicate "+elementType+" '" + elementName + "'.");
            elements.Add(elementName, element);
        }

        return elements;
    }

    private string GetAttribute(XElement element, string elementName, string attributeName)
    {
        var att = element.Attribute(attributeName);
        if (att == null)
            throw new Exception("No '" + attributeName + "' attribute found in " + elementName);
        return att.Value;
    }

    private (Dictionary<string, string>, Dictionary<string, string>) GetChildParentsAndLinkJoints(Dictionary<string, XElement> joints, Dictionary<string, XElement> links)
    {
        var pairs = new Dictionary<string, string>();
        var linkJoints = new Dictionary<string, string>();

        foreach (var joint in joints)
        {
            var child = joint.Value.Element("child");
            if (child == null)
                throw new Exception("No child found in: '" + joint.Key + "' joint");
            var childName = GetAttribute(child, "'" + joint.Key + "' child", "link");
            if(!links.ContainsKey(childName))
                throw new Exception("Child link ("+ childName + ") referred in "+joint.Key+" does NOT exists");

            var parent = joint.Value.Element("parent");
            if (parent == null)
                throw new Exception("No parent found in: '" + joint.Key + "' joint");
            var parentName = GetAttribute(parent, "'" + joint.Key + "' parent", "link");
            if (!links.ContainsKey(parentName))
                throw new Exception("Parent link (" + parentName + ") referred in " + joint.Key + " does NOT exists");

            if(pairs.ContainsKey(childName))
                throw new Exception("One joint ("+ joint.Key + ") cannot have two parents");

            pairs.Add(childName, parentName);

            if (linkJoints.ContainsKey(childName))
                throw new Exception("One link (" + childName + ") cannot have two joint");

            linkJoints.Add(childName, joint.Key);
        }

        return (pairs, linkJoints);
    }
    private List<string> GetNotChild(Dictionary<string, XElement> links, Dictionary<string, string> childParentPairs)
    {
        var notChildren = new List<string>();
        foreach(var link in links)
        {
            if(!childParentPairs.ContainsKey(link.Key))
                notChildren.Add(link.Key);
        }
        return notChildren;
    }

    private GameObject CreatePart(string linkName, GameObject parent,
        Dictionary<string, XElement> joints, Dictionary<string, XElement> links,
        Dictionary<string, string> linkJointPairs)
    {
        GameObject linkGameObject = new GameObject(linkName);
        var currentLink = links[linkName];

        // Create gameobject either from stl file or just simple new object
        var stlpath = GetSTLPath(currentLink);
        if (!string.IsNullOrEmpty(stlpath))
        {
            var visualObject = stlImporter.LoadFile(stlpath);
            SetPartColor(visualObject, currentLink);
            visualObject.name = "Visual";
            visualObject.transform.parent = linkGameObject.transform;
        }
        linkGameObject.name = linkName;
        linkGameObject.transform.parent = parent.transform;

        // Get joint element from urdf
        XElement currentJoint = null;
        var jointname = "";
        if (linkJointPairs.TryGetValue(linkName, out jointname))
        {
            joints.TryGetValue(jointname, out currentJoint);
        }

        // Add Robot Joint and Link to the new part
        CreateRobotLink(linkGameObject, currentLink, currentJoint);
        CreateRobotJoint(linkGameObject, currentJoint, currentLink);

        return linkGameObject;
    }

    private string GetSTLPath(XElement link) {
        var path = "";
        var linkName = GetAttribute(link,"link name", "name");
        try
        {
            var packageFolder = Path.GetDirectoryName(_filePath);
            var mesh = link.Element("visual").Element("geometry").Element("mesh");
            var meshPath = GetAttribute(mesh, "link mesh", "filename");
            meshPath = meshPath.Substring(10); // cut the "package://"
            path = Path.Combine(packageFolder, meshPath);
        }
        catch(Exception e)
        {
            Debug.LogWarning("URDFReader Cant find "+ linkName + "'s mesh path in stl file path getter: " + e.Message);
        }
        return path;
    }

    private void SetPartColor(GameObject linkGameObject, XElement link)
    {
        var renderer = linkGameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            var color = GetColor(link);
            var material = renderer.material;

            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            else if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            else
                Debug.LogWarning("URDFReader: Material on " + renderer.name + " has no supported color property.");

            // Set some Property for better appearance
            material.SetFloat("_Metallic", 0.75f);
            material.SetFloat("_Smoothness", 0.75f);
        }
        else
            Debug.LogWarning("Renderer not found");
    }

    private Color GetColor(XElement link)
    {
        var color = Color.orange;
        var linkName = GetAttribute(link, "link name", "name");
        try
        {
            var material = link.Element("visual").Element("material");
            var colorname = GetAttribute(material, "link material", "name");
            if (string.IsNullOrEmpty(colorname))
            {
                colorname = _randomColorCounter.ToString();
                AddColor(colorname, material);
                _randomColorCounter += 1;
            }
            color = Colors[colorname];
        }
        catch (Exception e)
        {
            Debug.LogWarning("URDFReader Cant find " + linkName + "'s color name or value: " + e.Message);
        }
        return color;
    }

    private RobotLink CreateRobotLink(GameObject linkGameObject,XElement link, XElement joint)
    {
        var robotLink = linkGameObject.AddComponent<RobotLink>();

        robotLink.linkName = GetAttribute(link, "link", "name");

        return robotLink;
    }

    private RobotJoint CreateRobotJoint(GameObject jointGameObject, XElement joint, XElement link)
    {
        var robotJoint = jointGameObject.AddComponent<RobotJoint>();
        robotJoint.jointName =string.Empty;

        if (joint == null)
            return robotJoint;

        robotJoint.jointName = GetAttribute(joint, "joint", "name");

        switch (GetAttribute(joint, "joint", "type"))
        {
            case "fixed":
                robotJoint.jointType = JointType.Fixed;
                break;
            case "revolute":
                robotJoint.jointType = JointType.Revolute;
                break;

            default:
                robotJoint.jointType = JointType.Unknown;
                break;
        }

        var origin = joint.Element("origin");
        if(origin != null){
            Vector3 xyz = ConvertToVector3(
                GetAttribute(origin, robotJoint.jointName + " joint origin", "xyz"),
                robotJoint.jointName + " joint origin xyz");

            robotJoint.initialLocalPosition = xyz;

            Vector3 rpy = ConvertToVector3(
                GetAttribute(origin, robotJoint.jointName + " joint origin", "rpy"),
                robotJoint.jointName + " joint origin rpy");

            var urdfRotation = Quaternion.Euler(rpy * Mathf.Rad2Deg);
            robotJoint.initialLocalRotation = urdfRotation;
        }

        var axis = joint.Element("axis");
        if (axis != null)
        {
            Vector3 axisLocal = ConvertToVector3(
                GetAttribute(axis, robotJoint.jointName + " joint axis", "xyz"),
                robotJoint.jointName + $" joint axis xyz");

            robotJoint.axisLocal = axisLocal;
        }
        else
        {
            robotJoint.axisLocal = Vector3.right;
        }

        robotJoint.ResetJoint();


        return robotJoint;
    }

    private GameObject CreateRootObject(string name)
    {
        var root = new GameObject(name);
        var robotController = root.AddComponent<RobotRootController>();
        var mapper = root.AddComponent<JointNameMapper>();
        var advancedPlayer = root.AddComponent<AdvancedPlayer>();
        advancedPlayer.RobotController = robotController;
        advancedPlayer.Mapper = mapper;
        if (PlayerWithTCPCanvasPrefab != null) { 
            var playerWithTCPCanvas = GameObject.Instantiate(PlayerWithTCPCanvasPrefab);
            var playerUIScript = playerWithTCPCanvas.GetComponent<PlayerUIScript>();
            playerUIScript.AddPlayer(advancedPlayer);
            var tcpUIScript = playerWithTCPCanvas.GetComponentInChildren<TCPUiScript>();
            if (tcpUIScript != null)
            {
                var tcpClient = root.AddComponent<TCPClientScript>();
                tcpUIScript.AddTCPClient(tcpClient);
                root.AddComponent<TCPClientPlayerRelayer>();
            }
            if(FileBrowserForMapperPrefab != null) {
                var fileBrowserMapperUI = GameObject.Instantiate(FileBrowserForMapperPrefab);
                var filePicker = fileBrowserMapperUI.GetComponent<RuntimeFilePicker>();
                var relayer = fileBrowserMapperUI.AddComponent<FilePickerMapperRelayer>();
                relayer.AddFilePicker(filePicker);
                relayer.AddMapper(mapper);
                uiContoller.AddManagedUI(fileBrowserMapperUI.GetComponent<Canvas>());
            }
            uiContoller.AddManagedUI(playerWithTCPCanvas.GetComponent<Canvas>());
        }
        return root;
    }

    private void CreateColors(Dictionary<string, XElement> materials)
    {
        foreach (var (colorName,material) in materials)
        {
            AddColor(colorName, material);
        }
        return;
    }
    private void AddColor(string colorName, XElement material)
    {
        string rgbaString = GetAttribute(material.Element("color"), colorName + " material color", "rgba");
        var colorValues = ConvertToFloatList(rgbaString);
        if (colorValues.Count == 4)
        {
            colors.Add(colorName, new Color(colorValues[0], colorValues[1], colorValues[2], colorValues[3]));
        }
        else
            Debug.LogWarning("URDFReader Can't parse " + colorName + " color");
    }

    private List<float> ConvertToFloatList(string floatListInString)
    {
        var list = new List<float>();
        floatListInString = floatListInString.Replace(".", ",");
        foreach (var floatString in floatListInString.Split(" "))
        {
            list.Add(float.Parse(floatString));
        }
        return list;
    }
    private Vector3 ConvertToVector3(string floatListInString, string name)
    {
        var floatList = ConvertToFloatList(floatListInString);
        if (floatList.Count != 3)
            throw new Exception(name + $" ({floatList.ToString()}) not 3 long");

        return new Vector3(floatList[0], floatList[1], floatList[2]);

    }

}
