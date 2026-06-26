using UnityEngine;

public class DungeonText : MonoBehaviour
{
    [SerializeField] private int quantidadeDeSalas;

    [SerializeField] string[] encontrou =  { "Encontrou um inimigo.", 
                             "Encontrou uma poção.", "Encontrou um tesouro", 
                             "Encontrou uma armadilha", "Encontrou a saída"};

    bool saiu;

    private void Update()
    {
        if (Input.anyKeyDown && quantidadeDeSalas > 0)
        {
            // AVANÇOU PARA UMA SALA (MENOS UMA PARA EXPLORAR)
            print("Entrou na sala " + quantidadeDeSalas);
            quantidadeDeSalas--;

            // O QUE TEM NA SALA
            int evento = Random.Range(0, encontrou.Length);
            print("Nesta sala você encontrou, " + encontrou[evento]);

            // APURA O QUE HOUVE NA SALA E DEFINE O PROXIMO PASSO DA EXPLORACAO
            if(evento == 0 || evento == 3)
            {
                print("Você morreu.");
                quantidadeDeSalas = 0;
            }
            else if(evento == 4)
            {
                print("Você encontrou a saida.");
                quantidadeDeSalas = 0;
            }

            else
            {
                print("Avança para próxima sala.");
            }
        }
    }
}
