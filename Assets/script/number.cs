using UnityEngine;

public class number : MonoBehaviour
{
    int number1 = 10;
    int number2 = 7;
    void Start()
    {
        int Result = number1 + number2;
        Debug.Log(Result);

        int Result1 = number1 - number2;
        Debug.Log(Result1);

        int Result2 = number1 * number2;
        Debug.Log(Result2);

        int Result3 = number1 / number2;
        Debug.Log(Result3);

        int Result4 = number1 % number2;
        Debug.Log(Result4);

        bool hasil = (number1 == number2) && (number1 > number2);
        Debug.Log(hasil);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
