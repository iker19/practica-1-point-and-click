using System;
using System.Data.Common;
using UnityEngine;
using UnityEngine.UI;

public class item 
{
    private int id;
    private string itemname;
    private Sprite image;
    private string description;

    public item(int buildid,string name, Sprite newimage, string newdesc)
    {
        id = buildid;
        image = newimage;
        itemname = name;
        description = newdesc;
    }

    public int getId()
    {
        return id;
    }
    public void setId(int newid)
    {
        id = newid;
    }
    public string getName()
    {
        return itemname;
    }
    public void setName(string newname)
    {
        itemname = newname;
    }
    public Sprite getImage()
    {
        return image;
    }
    public void setImage(Sprite newimage)
    {
        image = newimage;
    }
    public string getDesc()
    {
        return description;
    }
    public void setDesc(string newdesc)
    {
        description = newdesc;
    }
}
