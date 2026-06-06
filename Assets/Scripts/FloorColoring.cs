using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FloorColoring : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hintText; // тмп для вывода отсчета времени
    [SerializeField] private TextMeshProUGUI countdownText; // отсчет времени до исчезновения
    [SerializeField] private List<GameObject> boards = new List<GameObject>(); // платформы

    [SerializeField] private float showDuration = 3f;
    [SerializeField] private float hideDuration = 2f;

    private Color chosenColor;
    private List<GameObject> rightBoards = new List<GameObject>();

    void Start()
    {
        StartCoroutine(GameLoop());
    }
    IEnumerator GameLoop()
    {
        while (true)
        {
            rightBoards.Clear();
            chosenColor = usedColors[Random.Range(0, usedColors.Count )]; // назначить правильный цвет

            // рандомизировать платформы по цветам
            AssignRandomColors();

            // вывести цвет на экран
            ShowHint();

            SetAllVisible(true);
            for (float t = showDuration; t > 0; t -= 1f)
            {
                if(countdownText != null)
                    countdownText.text = Mathf.CeilToInt(t).ToString();
                yield return new WaitForSeconds(1f);
            }
            if(countdownText != null)
                countdownText.text = "";

            // убрать все платформы кроме правильных
            HideWrongPlatforms();
            yield return new WaitForSeconds(hideDuration);
        }
    }

    void AssignRandomColors()
    {
        for (int i = 0; i < boards.Count; i++)
        {
            Color rndColor = usedColors[Random.Range(0, usedColors.Count )];

            if (ColorsEqual(rndColor, chosenColor))
            {
                rightBoards.Add(boards[i]);
            }

            SetColor(boards[i], rndColor);
        }
        if(rightBoards.Count == 0)
        {

            int randint = Random.Range(0, boards.Count - 1);
            rightBoards.Add(boards[randint]);
            SetColor(boards[randint], chosenColor);
        }
    }
    bool ColorsEqual(Color a, Color b, float epsilon = 0.01f)
    {
        return Mathf.Abs(a.r - b.r) < epsilon &&
               Mathf.Abs(a.g - b.g) < epsilon &&
               Mathf.Abs(a.b - b.b) < epsilon;
    }
    void SetAllVisible(bool visible)
    {
        foreach (var board in boards)
            board.SetActive(visible);
    }

    void HideWrongPlatforms()
    {
        for (int i = 0; i < boards.Count; i++)
        {
            bool result = false;
            for(int j = 0; j < rightBoards.Count && !result; j++)
            {
                result = (boards[i] == rightBoards[j]);
            }
            boards[i].SetActive(result);
        }
    }

    void ShowHint()
    {
        if (hintText != null)
        {
            string colorName = ColorToRussianName(chosenColor);

            hintText.color = chosenColor;
            hintText.text = colorName;
        }
    }

    void SetColor(GameObject go, Color color)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.material.color = color;
        }
    }
    List<Color> usedColors = new List<Color>
    {
        Color.black,
        Color.white,
        Color.yellow,
        Color.red,
        Color.green,
        Color.blue,
        Color.orange
    };
    string ColorToRussianName(Color color)
    {
        Dictionary<Color, string> colorNames = new()
    {
        { Color.black, "Чёрный" },
        { Color.white, "Белый" },
        { Color.yellow, "Жёлтый" },
        { Color.red, "Красный" },
        { Color.green, "Зелёный" },
        { Color.blue, "Синий" },
        { Color.orange, "Оранжевый" }
    };

        float minDistance = float.MaxValue;
        string result = "Неизвестный цвет";

        foreach (var pair in colorNames)
        {
            float distance =
                Mathf.Pow(color.r - pair.Key.r, 2) +
                Mathf.Pow(color.g - pair.Key.g, 2) +
                Mathf.Pow(color.b - pair.Key.b, 2);

            if (distance < minDistance)
            {
                minDistance = distance;
                result = pair.Value;
            }
        }

        return result;
    }
}
