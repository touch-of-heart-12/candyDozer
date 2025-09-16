using UnityEngine;
using System.Collections;

public class Sample : MonoBehaviour
{
    Coroutine cor;
    Vector3 vec;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cor = StartCoroutine(Method());
        StartCoroutine(CandyMove());

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StopCoroutine(cor);
        }
        transform.Rotate(vec);

    }
    IEnumerator Method()
    {
        int n = 1;
        Debug.Log("hi");
        yield return new WaitForSeconds(2f);
        Debug.Log("Coro");
        yield return null;
        while (n < 100)
        {
            Debug.Log(++n);
            yield return new WaitForSeconds(1f);

        }
    }
    IEnumerator CandyMove()
    {
        yield return new WaitForSeconds(2f);
        vec.x = 1;
        yield return new WaitForSeconds(5f);
        vec.x = 0;
        vec.y = 1;
        yield return new WaitForSeconds(5f);
        vec.x = 1;
        yield return new WaitForSeconds(5f);
        vec.z = 2;
    }

}
