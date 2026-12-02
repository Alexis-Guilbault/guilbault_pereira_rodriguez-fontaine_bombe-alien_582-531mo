using System.Collections;
using System.Collections.Generic;
using Kino;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public AnalogGlitch AnalogGlitch;

    private bool buttonPuzzle;
    private bool potPuzzle;
    private bool encoPuzzle;

    public int test1;
    public int test2;

    private int encoProgress;
    private int buttonProgress;
    public int[] playerSequence = new int[3];
    public int pot1pos;
    public int pot2pos;
    private int pot1goal = 0;
    private int pot2goal = 0;
    private int[] sequence1 = new int[3];
    private int[] sequence2 = new int[3];
    private int[] sequence3 = new int[3];

    // Start is called before the first frame update
    void Start()
    {
        pot1goal = Random.Range(1, 101);
        pot2goal = Random.Range(1, 101);

        Debug.Log(pot1goal);
        Debug.Log(pot2goal);

        int sequence1code = Random.Range(1, 7);
        int sequence2code = Random.Range(1, 7);
        int sequence3code = Random.Range(1, 7);

        switch (sequence1code)
        {
            case 1:
                sequence1[0] = 1;
                sequence1[1] = 2;
                sequence1[2] = 3;
                break;
            case 2:
                sequence1[0] = 2;
                sequence1[1] = 1;
                sequence1[2] = 3;
                break;
            case 3:
                sequence1[0] = 2;
                sequence1[1] = 3;
                sequence1[2] = 1;
                break;
            case 4:
                sequence1[0] = 3;
                sequence1[1] = 1;
                sequence1[2] = 2;
                break;
            case 5:
                sequence1[0] = 1;
                sequence1[1] = 3;
                sequence1[2] = 2;
                break;
            case 6:
                sequence1[0] = 3;
                sequence1[1] = 2;
                sequence1[2] = 1;
                break;
        }

        switch (sequence2code)
        {
            case 1:
                sequence2[0] = 1;
                sequence2[1] = 2;
                sequence2[2] = 3;
                break;
            case 2:
                sequence2[0] = 2;
                sequence2[1] = 1;
                sequence2[2] = 3;
                break;
            case 3:
                sequence2[0] = 2;
                sequence2[1] = 3;
                sequence2[2] = 1;
                break;
            case 4:
                sequence2[0] = 3;
                sequence2[1] = 1;
                sequence2[2] = 2;
                break;
            case 5:
                sequence2[0] = 1;
                sequence2[1] = 3;
                sequence2[2] = 2;
                break;
            case 6:
                sequence2[0] = 3;
                sequence2[1] = 2;
                sequence2[2] = 1;
                break;
        }

        switch (sequence3code)
        {
            case 1:
                sequence3[0] = 1;
                sequence3[1] = 2;
                sequence3[2] = 3;
                break;
            case 2:
                sequence3[0] = 2;
                sequence3[1] = 1;
                sequence3[2] = 3;
                break;
            case 3:
                sequence3[0] = 2;
                sequence3[1] = 3;
                sequence3[2] = 1;
                break;
            case 4:
                sequence3[0] = 3;
                sequence3[1] = 1;
                sequence3[2] = 2;
                break;
            case 5:
                sequence3[0] = 1;
                sequence3[1] = 3;
                sequence3[2] = 2;
                break;
            case 6:
                sequence3[0] = 3;
                sequence3[1] = 2;
                sequence3[2] = 1;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (pot1pos == pot1goal && pot2pos == pot2goal)
        {
            potPuzzle = true;
        }
        if (encoProgress == 7)
        {
            encoPuzzle = true;
        }
        
        if (playerSequence == sequence1 && buttonProgress == 0)
        {
            buttonProgress += 1;
            playerSequence[0] = 0;
            playerSequence[1] = 0;
            playerSequence[2] = 0;
        }
        if (playerSequence == sequence2 && buttonProgress == 1)
        {
            buttonProgress += 1;
            playerSequence[0] = 0;
            playerSequence[1] = 0;
            playerSequence[2] = 0;
        }
        if (playerSequence == sequence3 && buttonProgress == 2)
        {
            buttonPuzzle = true;
            playerSequence[0] = 0;
            playerSequence[1] = 0;
            playerSequence[2] = 0;
        }

        if (buttonPuzzle && potPuzzle && encoPuzzle)
        {
            //Fonction allumer bouton vert
        }

        changeVideo(test1, test2);
    }

    void changeVideo(float valeur1, float valeur2)
    {
        float valeur1modifiee = 100-Mathf.Abs(pot1goal - valeur1);
        float valeur2modifiee = 100-Mathf.Abs(pot2goal - valeur2);

        float maxVal1 = 0.605f;
        float maxVal2 = 0.273f;
        float maxVal3 = 0.05f;
        float maxVal4 = 0.753f;

        AnalogGlitch.scanLineJitter = maxVal1 * (valeur1modifiee / Mathf.Abs(pot1goal - 100));
        AnalogGlitch.verticalJump = maxVal2 * (valeur1modifiee / Mathf.Abs(pot1goal - 100));
        AnalogGlitch.horizontalShake = maxVal3 * (valeur2modifiee / Mathf.Abs(pot2goal - 100));
        AnalogGlitch.colorDrift = maxVal4 * (valeur2modifiee / Mathf.Abs(pot2goal - 100));
    }
}
