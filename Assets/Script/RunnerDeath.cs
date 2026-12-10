using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RunnerDeath : MonoBehaviour
{
    [Header("Áudio")]
    public AudioClip somDano;

    private bool jaMorreu = false;
    private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Hazard") && !jaMorreu)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        jaMorreu = true;

        if (anim != null) anim.SetTrigger("hurt");
        if (rb != null) rb.linearVelocity = Vector2.zero;

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length >= 2)
        {
            sources[0].Stop(); 

            if (somDano != null)
                sources[1].PlayOneShot(somDano); 
        }

        RunnerManager runner = FindObjectOfType<RunnerManager>();
        if (runner != null) runner.enabled = false;

        StartCoroutine(RotinaMorte());
    }

    IEnumerator RotinaMorte()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}