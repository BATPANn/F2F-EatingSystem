using System.Collections;
using UnityEngine;

public class F2FEatingSystem : MonoBehaviour
{


    private bool CanInteract = true;
    private int SliceEaten = 0;
    [SerializeField] private GameObject[] pizzapieces;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip eatingclip;
    

    // Update is called once per frame
    void Update()
    {
        
        if(CanInteract == true)
        {

            if(Input.GetMouseButtonDown(0))
            {

                Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                RaycastHit hit;

                if(Physics.Raycast(ray, out hit, 5f))
                {

                    if (hit.collider.CompareTag("Pizza"))
                    {


                        if (SliceEaten >= 4) return;

                        StartCoroutine(EatPizzaCO());


                    }


                }


            }


        }


    }


    IEnumerator EatPizzaCO()
    {


        CanInteract = false;

        source.PlayOneShot(eatingclip);

        if(SliceEaten == 0)
        {
            SliceEaten = 1;
            pizzapieces[0].SetActive(false);
        }
        else if(SliceEaten == 1)
        {
            SliceEaten = 2;
            pizzapieces[1].SetActive(false);
        }
        else if(SliceEaten == 2)
        {
            SliceEaten = 3;
            pizzapieces[2].SetActive(false);
        }
        else if(SliceEaten == 3)
        {
            SliceEaten = 4;
            pizzapieces[3].SetActive(false);
        }

        yield return new WaitForSeconds(1f);

        CanInteract = true;



    }


}
