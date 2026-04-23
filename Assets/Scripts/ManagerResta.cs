using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ManagerResta : MonoBehaviour
{
    public TextMeshProUGUI txtMP_Resultado;
    public TMP_InputField InputNum1;
    public TMP_InputField InputNum2;
    float Num1;
    float Num2;

    // Start is called before the first frame update
    void Start()
    {
        txtMP_Resultado.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void resta(){
        Num1 = float.Parse(InputNum1.text);
        Num2 = float.Parse(InputNum2.text);
        txtMP_Resultado.gameObject.SetActive(true);
        txtMP_Resultado.text = "El resultado de la resta entre "+ Num1 + " y " + Num2 + " es " + (Num1-Num2).ToString();
    }
}
