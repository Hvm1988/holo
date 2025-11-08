using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponSelector : MonoBehaviour
{
    [Header("Kéo model súng vào theo thứ tự")]
    public GameObject[] weapons;

    [Header("Thời gian mỗi súng (giây)")]
    public float timePerWeapon = 5f;

    [Header("Text hiển thị thời gian (MM:SS:MS)")]
    public TMP_Text timeTextTMP;   // TextMeshPro
    public Text timeTextUI;        // Text thường

    [Header("Phím chuyển tay (tuỳ chọn)")]
    public KeyCode nextKey = KeyCode.RightArrow;
    public KeyCode prevKey = KeyCode.LeftArrow;

    int currentIndex = -1;
    float timer = 0f;

    void Start()
    {
        HideAll();

        if (weapons != null && weapons.Length > 0)
            ShowByIndex(0);
    }

    void Update()
    {
        // Chuyển tay bằng phím
        if (Input.GetKeyDown(nextKey))
            NextWeapon();

        if (Input.GetKeyDown(prevKey))
            PreviousWeapon();

        // Đếm thời gian cho khẩu hiện tại
        if (currentIndex >= 0 && weapons.Length > 0)
        {
            timer += Time.deltaTime;

            if (timer >= timePerWeapon)
            {
                NextWeapon(); // tự đổi sang súng tiếp theo, ShowByIndex sẽ reset timer
            }
        }

        UpdateTimeText();
    }

    void HideAll()
    {
        if (weapons == null) return;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i])
                weapons[i].SetActive(false);
        }
    }

    public void ShowByIndex(int index)
    {
        if (weapons == null || weapons.Length == 0) return;

        if (index < 0 || index >= weapons.Length)
        {
            Debug.LogWarning("Weapon index out of range: " + index);
            return;
        }

        HideAll();

        if (weapons[index])
            weapons[index].SetActive(true);

        currentIndex = index;
        timer = 0f; // reset thời gian khi sang súng mới
        UpdateTimeText();
    }

    public void NextWeapon()
    {
        if (weapons == null || weapons.Length == 0) return;

        int next = currentIndex + 1;
        if (next >= weapons.Length) next = 0;
        ShowByIndex(next);
    }

    public void PreviousWeapon()
    {
        if (weapons == null || weapons.Length == 0) return;

        int prev = currentIndex - 1;
        if (prev < 0) prev = weapons.Length - 1;
        ShowByIndex(prev);
    }

    void UpdateTimeText()
    {
        if (timeTextTMP == null && timeTextUI == null) return;

        // timer tính bằng giây, đổi sang mili giây để format
        int totalMilliseconds = Mathf.FloorToInt(timer * 1000f);
        int minutes = totalMilliseconds / 60000;
        int seconds = (totalMilliseconds % 60000) / 1000;
        int milliseconds = totalMilliseconds % 1000;

        string formatted =
            minutes.ToString("00") + ":" +
            seconds.ToString("00") + ":" +
            milliseconds.ToString("000");

        if (timeTextTMP) timeTextTMP.text = formatted;
        if (timeTextUI) timeTextUI.text = formatted;
    }
}
