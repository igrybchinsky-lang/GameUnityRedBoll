using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControler : MonoBehaviour
{
    private MeshRenderer _mesh;
    public float speed = 3;
    private int i=0;
        public Vector3 target = new Vector3(2, 2, 0);
    public Vector3 target1 = new Vector3(2, 2, 0);
    public Vector3 target2 = new Vector3(-2, 2, 0);
    public Vector3 target3 = new Vector3(-2, 2, 0);
    public Vector3 target4 = new Vector3(-2, 2, 0);
    public Vector3 target5 = new Vector3(-2, 2, 0);
    public Vector3 target0 = new Vector3(0, 0, 0);
    public Text scoreText;
    public Text textfinal;

  
    

      int[] numbers = {1, 2, 3, 4, 5, 6};
      int[] mixArray; 
    
     private void Awake() {
           _mesh = GetComponent<MeshRenderer>();
      }
      //public int nm=2;
      
      private void Start() {

        int r = Random.Range(0, 5);
         
         mixArray = Mix(numbers);
         
     if (mixArray[i]==r)
     {
        transform.position = target;
        textfinal.text = "Now the result is in the " + r ;}
         else if (mixArray[i]==r+1)
            {
                 Debug.Log("Not Correct, but I will remember"); 
            transform.position = target;
            textfinal.text = "Now the result is in the " + r ;
              }
              else if (mixArray[i]==r+2){
                Debug.Log("Not Correct, but I will remember");
               transform.position = target;
               textfinal.text = "Now the result is in the " + r ;
              }
              else if (mixArray[i]==r+3){
                Debug.Log("Not Correct, but I will remember");
               transform.position = target;
               textfinal.text = "Now the result is in the " + r ;
              }
              else if (mixArray[i]==r+4){
                Debug.Log("Not Correct, but I will remember");
               transform.position = target;
               textfinal.text = "Now the result is in the " + r ;
              }
               else if (mixArray[i]==r+5){
                Debug.Log("Not Correct, but I will remember");
               transform.position = target;
               textfinal.text = "Now the result is in the " + r ;
              }
         }
      
        
      
   // private void Update()
   //  {    
   //          mixArray = Mix(numbers);
        
           
   //      if (mixArray[i]==2)
   //      {
   //      transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
   //      }
   // //    else{
   // //          transform.position = Vector3.MoveTowards(transform.position, target2, speed * Time.deltaTime);
            
   // //      }
   //   }
    
         private void OnTriggerEnter(Collider other) {
            if(other.gameObject.tag =="Correct"){
              _mesh.material.color = Color.green;
              scoreText.text = "Correct!";}
              else{
              _mesh.material.color = Color.red;
              scoreText.text = "Not Correct, but I will remember";}
           //  Destroy(other.gameObject);
             
            //  scoreText.text = "Score: "+ _score;
            //  else
           //   scoreText.text= "You win!";
         }
         int[] Mix (int [] num)
         {
            for (int a = 0; a< num.Length; a++)
            {
                int currentValue=num[a];
                int randomIndex = Random.Range(a, num.Length);
                num[a] = num[randomIndex];
                num[randomIndex] = currentValue;
            }
            return num;
         }
        //  private void NumberinArray(){
        //       mixArray = Mix(numbers);
        //     if (Input.GetKeyUp(KeyCode.D)){
        //         i++;
        //     }
        //  }

}
