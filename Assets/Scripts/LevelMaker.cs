using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelMaker : MonoBehaviour
{
    public GameObject[] Sprites;

    public Transform[] uPoints;
    public Transform[] lPoints;

    public TMP_Text scoreText;
    private int scoreCount = 0;

    public List<GameObject> mainSprites = new List<GameObject>();
    public List<GameObject> selectedSprites = new List<GameObject>();

    public List<GameObject> allSprites = new List<GameObject>();
    
    public Button quitButton;
    public TMP_Text timerText;
    public float totalTime;
    public int incrementTimeCounter = 2; 
    
    public AudioClip SelectcardSound;
    public AudioClip CardMatchSound;
    public AudioClip WrongCardSound;

    public Animator curtainAnimator;
    
    void Start()
    {   
        PlayerPrefs.SetInt("Score",0);
        scoreText.text = "Score: " + scoreCount.ToString();
        ClearLevel();
        MakeLevel();
        quitButton.onClick.AddListener(() => GameManager.Instance.Quit());
    }

    void Update()
    {   
        if(incrementTimeCounter < 0)
        {
            totalTime += 10;
            incrementTimeCounter = 2;
        }

        if(totalTime > 1)
        {
            totalTime -= Time.deltaTime;
            int wholeSeconds = Mathf.CeilToInt(totalTime);
            timerText.text = "Timer: " + wholeSeconds.ToString();
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }

    void MakeLevel()
    {       
            curtainAnimator.SetTrigger("Curtain");
            for(int i=0;i<uPoints.Length;i++)
            {
                int r = Random.Range(0,Sprites.Length);
                GameObject Instance = Instantiate(Sprites[r],uPoints[i].position,uPoints[i].rotation);
                Instance.GetComponent<BoxCollider2D>().enabled = false;
                mainSprites.Add(Instance);
                allSprites.Add(Instance);
            }

            for(int i=0;i<lPoints.Length;i++)
            {
                int r = Random.Range(0,Sprites.Length);
                GameObject Instance = Instantiate(Sprites[r],lPoints[i].position,lPoints[i].rotation);
                allSprites.Add(Instance);
            }

    }

    public void SpriteSelected(GameObject clickedObject)
    {   
        clickedObject.GetComponent<Animator>().SetTrigger("Select");
        selectedSprites.Add(clickedObject);
        GameManager.Instance.PlaySound(SelectcardSound);

        if(selectedSprites.Count == mainSprites.Count)
        {
            bool isMatch = true;
            for(int i=0;i<mainSprites.Count;i++)
            {
                if(!selectedSprites[i].CompareTag(mainSprites[i].tag))
                {
                    isMatch = false;
                    break;
                }

            }

            if(isMatch)
            {   
                incrementTimeCounter--;
                totalTime += 5;
                GameManager.Instance.PlaySound(CardMatchSound);
                StartCoroutine(CardMatched());

            }

            else
            {

                GameManager.Instance.PlaySound(WrongCardSound);
                incrementTimeCounter = 2;
                StartCoroutine(WrongMatch());
    
            }

            // Reset selection for next round

        }
    }

    IEnumerator WrongMatch()
    {
        yield return new WaitForSeconds(0.1f);
        for(int i=0;i<selectedSprites.Count;i++)
            {
                selectedSprites[i].transform.GetChild(0).gameObject.SetActive(false);
                selectedSprites[i].transform.GetComponent<BoxCollider2D>().enabled = true;
            }
           selectedSprites.Clear();

    }

    void ClearLevel()
    {
        for(int i = 0;i<allSprites.Count;i++)
        {
            Destroy(allSprites[i]);
        }
        allSprites.Clear();
        mainSprites.Clear();
        selectedSprites.Clear();
    }

    public void ResetLevel()
    {
        ClearLevel();
        MakeLevel();
    }

    void SetScore()
    {
        scoreCount++;
        scoreText.text = "Score: " + scoreCount.ToString();
        if(scoreCount > PlayerPrefs.GetInt("HighScore",0))
        {
            PlayerPrefs.SetInt("HighScore",scoreCount);
            PlayerPrefs.Save();
        }
        PlayerPrefs.SetInt("Score",scoreCount);     

    }

    IEnumerator CardMatched()
    {
        yield return new WaitForSeconds(0.1f);
        SetScore();
        ClearLevel();
        MakeLevel();

    }

}
