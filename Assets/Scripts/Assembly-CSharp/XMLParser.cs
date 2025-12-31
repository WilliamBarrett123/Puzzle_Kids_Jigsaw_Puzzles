using System.Xml.Linq;

public class XMLParser
{
	public enum FileLocation
	{
		ApplicationResource = 1,
		PersistantResource = 2
	}

	public static XDocument ParseXML(string path, FileLocation location, bool isEncrypted = true, bool FromDirectory = false)
	{
		return null;
	}

	public static bool fileExists(string path, FileLocation location)
	{
		return false;
	}

	public static void deleteDirectory(string DirectoryName)
	{
	}

	public static bool fileExistsInDirectory(string path)
	{
		return false;
	}

	public static void SaveXMLToPath(XDocument xDoc, string fileName, string DirectoryName, bool doEncrypt = true, bool doSavePrefs = true)
	{
	}

	public static void SaveXML(XDocument xDoc, string fileName, bool doEncrypt = true, bool doSavePrefs = true)
	{
	}

	public static bool CheckIfDataEdited(string fileName, string xmlString)
	{
		return false;
	}

	public static void deleteFile(string path, FileLocation location)
	{
	}
}
