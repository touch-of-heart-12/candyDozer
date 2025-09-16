using Unity.VisualScripting;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject[] candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1")) Shot();
    }
    GameObject SampleCandy()
    {
        int index = Random.Range(0, candyPrefabs.Length);
        return candyPrefabs[index];
    }
    Vector3 GetInstantiatePosition()
    {
        float x = baseWidth * (Input.mousePosition.x / Screen.width) - (baseWidth / 2);
        return transform.position + new Vector3(x, 0, 0);
    }
    public void Shot()
    {

        if (candyManager.GetCandyAmount() <= 0) return;
        GameObject candy = (GameObject)Instantiate(
            SampleCandy(),//何を
            GetInstantiatePosition(),//どこに
            Quaternion.identity//どの向きで
        );

        candy.transform.parent = candyParentTransform;

        //一時停止
        //Debug.Break();

        //cadnyオブジェクトのRigidbodyを取得し力と回転を加える
        Rigidbody candyRifidBody = candy.GetComponent<Rigidbody>();
        candyRifidBody.AddForce(transform.forward * shotForce);
        candyRifidBody.AddTorque(new Vector3(0, shotTorque, 0));
        candyManager.ConsumeCandy();
    }
}
