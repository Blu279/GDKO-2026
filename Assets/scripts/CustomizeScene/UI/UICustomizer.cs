using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UICustomizer : MonoBehaviour
{
    private List<UI_customizePicker> _customizePickers;

    void Start()
    {
        _customizePickers = GetComponentsInChildren<UI_customizePicker>().ToList();
    }

    public void updatePickersState()
    {
        _customizePickers.ForEach(picker => 
        {
            picker.UpdateSpriteID();
        });
    }
}
