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

    private string filePath;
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
            filePath = path;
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
        colors = CreateColors(materials);
                
        var linkElements = GetElements(robotElement, "link");

        var jointElements = GetElements(robotElement, "joint");

        var childParentPairs = GetChildParents(jointElements, linkElements);

        var createdLinks = new Dictionary<string, GameObject>();

        // First create links wo parent
        var parentsOnly = GetNotChild(linkElements, childParentPairs);
        foreach(var parent in parentsOnly)
        {
            createdLinks.Add(parent, CreatePart(parent, root, jointElements, linkElements));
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
                    createdLinks.Add(childName, CreatePart(childName, createdLinks[parentName], jointElements, linkElements));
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

    private Dictionary<string, string> GetChildParents(Dictionary<string, XElement> joints, Dictionary<string, XElement> links)
    {
        var pairs = new Dictionary<string, string>();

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
                throw new Exception("One joint ("+childName+") cannot have two parents");

            pairs.Add(childName, parentName);
        }

        return pairs;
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
        Dictionary<string, XElement> joints, Dictionary<string, XElement> links)
    {
        var linkGameObject = new GameObject(linkName);
        linkGameObject.transform.parent = parent.transform;
        //Todo create link and joint component
        return linkGameObject;
    }
    private string getSTLPath(XElement link) => "";

    private RobotLink CreateRobotLink(XElement link, XElement joint) => null;

    private RobotJoint CreateRobotJoint(XElement joint, XElement link) => null;

    private GameObject CreateRootObject(string name)
    {
        // TODO: Add RobotController, AdvancedPlayer, JointMapper, UI
        return new GameObject(name);
    }

    private Dictionary<string, Color> CreateColors(Dictionary<string, XElement> materials)
    {
        var colors = new Dictionary<string, Color>();
        foreach (var (colorName,material) in materials)
        {
            // TODO: Create Colors from Color element rgba attributes

        }
        return colors;
    }

}
