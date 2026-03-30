using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    public Rigidbody box;

    private Coroutine goodByeRoutine;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
        //InvokeRepeating(nameof(RandomSpawn), 0, 5f);

        //StartCoroutine(Hello());
        //goodByeRoutine = StartCoroutine(Goodbye());
        //StartCoroutine(MoveBox());
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
            RandomSpawn();
            yield return new WaitForSeconds(3);
        }
    }

    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator MoveBox()

    {
        while (true)
        { 
            box.linearVelocity = 10 * Vector3.up;
            yield return new WaitForSeconds(3);
            box.linearVelocity = 10 * Vector3.right;
            yield return new WaitForSeconds(3);
            box.linearVelocity = 10 * Vector3.down;
            yield return new WaitForSeconds(3);
            box.linearVelocity = 10 * Vector3.left;
        }
    }

    //private void Update()
    //{
    //    if (Time.time > 5)
    //    {
    //        if (goodByeRoutine != null)
    //        {
    //            StopCoroutine(goodByeRoutine);
    //        }
    //    }
    //}

    IEnumerator Goodbye()
    {
        while (true)
        {
            //yield return new WaitForSeconds(1);
            Debug.Log("Bye " + Time.frameCount + " " + Time.time);

            yield return null;

            //if (Time.time > 5)
            //{
            //    yield break;
            //}

            yield return Hello();
        }
        
    }

    IEnumerator Hello()
    {
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
        Debug.Log("Hello " + Time.frameCount);
        yield return null;
    }

}