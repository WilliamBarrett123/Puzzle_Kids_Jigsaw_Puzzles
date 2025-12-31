using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CategoriesIcons
{
	public string BundleName;

	public Sprite imgSprite;

	public bool isDefault;

	public List<DependCategoriesIcons> lstDependentBundles;
}
