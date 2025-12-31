using System;
using System.Collections.Generic;

[Serializable]
public class Layer
{
	public string name;

	public List<float> rect;

	public int parentIndex;

	public string color;

	public bool isFilled;

	public string imageId => null;

	public string PartId => null;
}
