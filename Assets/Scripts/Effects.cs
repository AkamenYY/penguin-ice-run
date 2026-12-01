using UnityEngine;
using UnityEngine.Rendering;

// ЭФФЕКТЫ («сок»): частицы и общий выключатель для видео «до / после» (клавиша J).
// Тряска — в CameraFollow.Shake, стоп-кадр — в GameManager.HitStop, вспышка врага — в Enemy.Flash.
public static class Effects
{
    public static bool On = true;   // false — все эффекты выключены (для сравнения «до / после»)

    static JuiceSettings settings;
    public static JuiceSettings S
    {
        get
        {
            if (settings == null) settings = Resources.Load<JuiceSettings>("Juice_Settings");
            return settings;
        }
    }

    // короткий взрыв частиц в точке. Префаб сам удалится, когда частицы закончатся (Stop Action = Destroy)
    public static void Burst(GameObject prefab, Vector3 position)
    {
        if (!On || prefab == null) return;
        Object.Instantiate(prefab, position, prefab.transform.rotation);   // поворот из префаба (пыль лежит на земле)
    }

    // J: включить / выключить все эффекты, вместе с пост-обработкой (Volume)
    public static void Toggle()
    {
        On = !On;
        ApplyVolumes();
    }

    public static void ApplyVolumes()
    {
        GameObject g = GameObject.Find("Global Volume");   // один объект пост-обработки на сцену
        if (g != null) g.GetComponent<Volume>().enabled = On;
    }
}
