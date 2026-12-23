using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class ClickCatcherGraphic : MaskableGraphic
{
    //No ens cal fer cap override de OnPopulateMesh : MaskableGraphic ja s'encarrega de gestionar el Raycast
}
