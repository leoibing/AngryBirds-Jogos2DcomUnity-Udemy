using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MorteArea : MonoBehaviour {

	void OnTriggerExit2D(Collider2D col)
	{
		if(col.CompareTag("pass"))
		{
			Destroy (col.gameObject);
		}

		/*if (col.CompareTag("Player"))
		{
			Destroy(col.gameObject);
			GAMEMANAGER.instance.passarosNum -= 1;
			GAMEMANAGER.instance.passarosEmCena = 0;
			GAMEMANAGER.instance.passaroLancado = false;
		}*/
	}
}
