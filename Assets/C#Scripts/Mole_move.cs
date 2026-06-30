using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class Mole_move : MonoBehaviour
{
    bool mole = true;
    public TextMeshProUGUI count;
    public TextMeshProUGUI clock;
    static int scoalcount;
    Renderer Renderer;
    float time = 60;
    float i = 3;
    // Start is called before the first frame update
    void Start()
    {
        Renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        i -= Time.deltaTime;
        if (i <= 0)
        {
            mole = true ;
            transform.position = new Vector3(transform.position.x , 0.5f ,transform.position.z);
            Renderer.material.color = Color.red;
            i = Random.Range(0,5);
            if(time <= 30)
            {
                i -= 1;
            }
        }
        if(i >= 4)
        {
            transform.position = new Vector3(transform.position.x, -0.5f, transform.position.z);
        }
        if (time <= 30)
        {
            if (i >= 3)
            {
                transform.position = new Vector3(transform.position.x, -0.5f, transform.position.z);
            }
        }
            if (time > 0)
        {
            time -= Time.deltaTime;
        }
        clock.text = "Clock" + Mathf.RoundToInt(time);
    }
    private void OnMouseDown()
    {  
        if (mole)
        {
            scoalcount++;
            Renderer.material.color = Color.blue;
            count.text = "Scoal" + scoalcount;
            mole = false;
        }
    }
}
