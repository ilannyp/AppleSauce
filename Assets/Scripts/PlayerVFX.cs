using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerVFX : MonoBehaviour
{
    Animator animator;
    [SerializeField] GameObject animPrefab;
    private GameObject animObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(parentAnimator.runtimeAnimatorController.name);
    }
    public void PlayDeathFX()
    { 
        StartCoroutine(PlayDeathAnim());
    }
    IEnumerator PlayDeathAnim()
    {
        animObj = Instantiate(animPrefab, transform.position, transform.rotation);
        if (GetComponent<PlayerIdentity>().PlayerNumber == 1)
            animObj.GetComponent<Animator>().Play("KnuckleDeath", 0, 0.0f);
        else
            animObj.GetComponent<Animator>().Play("BatDeath", 0, 0.0f);
        yield return new WaitForSeconds(2.0f);
        Destroy(animObj);
    }
}
