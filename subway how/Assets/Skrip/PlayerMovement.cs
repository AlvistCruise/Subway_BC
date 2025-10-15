using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    public float moveSpeed= 5f;
    public float laneDistance=2.5f; //jarak antar jalur kiri/tengah/kanan
    public float jumpForce=7f;

    private int currentLane=1; // 0=kiri,1=tengah,2=kanan
    private bool isGrounded;
    private bool jumpRequested= false;
    // Start is called before the first frame update
    void Start()
    {
        rb=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //pindah jalur
        if(Input.GetKeyDown(KeyCode.LeftArrow) && currentLane>0){
            currentLane--;
        }
        else if(Input.GetKeyDown(KeyCode.RightArrow) && currentLane<2){
            currentLane++;
        }

        //lompat
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded){
            rb.velocity=new Vector3(rb.velocity.x, 0f, rb.velocity.z); //rezet Y
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded=false;
        }

        //move ke jalur yang benar
        Vector3 targetPosition = transform.position;
        targetPosition.x = (currentLane-1)* laneDistance;
        transform.position=Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 10f);
    }

    private void FixedUpdate()
    {
        //Gerakan maju dinonaktifkan sesuai request
        rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y, 0f);

        if(jumpRequested)
        {
            rb.velocity= new Vector3(rb.velocity.x, 0f, rb.velocity.z); //reset Y agar konsisten
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded= false;
            jumpRequested= false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground")){
            isGrounded= true;
        }
    }
}
