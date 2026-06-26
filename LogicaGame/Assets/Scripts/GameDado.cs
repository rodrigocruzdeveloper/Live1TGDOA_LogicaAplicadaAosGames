using UnityEngine;

public class GameDado : MonoBehaviour
{
    [SerializeField] private int rodadas;
    [SerializeField] private int ladosDoDado;

    int jogador1_dado;
    int jogador1_pontuacao;
    
    int jogador2_dado;
    int jogador2_pontuacao;

    bool jogando;

    private void Start()
    {
        jogador1_pontuacao = 0;
        jogador2_pontuacao = 0;
        
        if(rodadas > 0)
        {
            jogando = true;
        }
    }

    private void Update()
    {

        if (Input.anyKeyDown)
        {
            if(jogando == true)
            {
                // CONTROLA DA QUANTIDADE DE RODADAS
                rodadas--;
                print("Rodada atual:" + (rodadas + 1) + " | Restam: " + rodadas + " rodadas");

                // JOGARAM OS DADOS
                jogador1_dado = Dado(ladosDoDado);
                jogador2_dado = Dado(ladosDoDado);

                // EXIBIR OS VALORES SORTEADOS
                print("Dado do jogador 1: " + jogador1_dado);
                print("Dado do jogador 2: " + jogador2_dado);
               
                // PROCESSAR A RODADA E VERIFICAR O GANHADOR OU EMPATE
                if (jogador1_dado == jogador2_dado)
                {
                    print("Empate! Não houve, vencedor na rodada.");
                }
                else
                {
                    if (jogador1_dado > jogador2_dado)
                    {
                        jogador1_pontuacao++;
                        print("Jogador 1, venceu a rodada");
                    }
                    else
                    {
                        jogador2_pontuacao++;
                        print("Jogador 2, venceu a rodada");
                    }
                }

                // SEPARA VISUALMENTE AS RODADAS
                print("Pontuação atual:");
                print("Jogador 1:" + jogador1_pontuacao);
                print("Jogador 2:" + jogador2_pontuacao);
                print("-------------------------");

                // EXIBE O RESULTADO FINAL DO JOGO
                if(rodadas == 0)
                {
                    jogando = false;

                    if(jogador1_pontuacao == jogador2_pontuacao)
                    {
                        print("Final do jogo, empataram.");
                    }
                    else
                    {
                        if(jogador1_pontuacao > jogador2_pontuacao)
                        {
                            print("Final do jogo. Jogador 1, venceu!");
                        }
                        else
                        {
                            print("Final do jogo. Jogador 2, venceu!");
                        }
                    }
                }


            }
            else
            {
                // MENSAGEM DE VALIDAÇÃO SOBRE O FIM OU NÃO EXECUÇÃO DA PARTIDA
                if (jogando == true && rodadas == 0)
                {
                    print("Partida encerrada.");
                }
                else if(jogando == false && rodadas <= 0)
                {
                    print("Falta de definição da quantidade de rodadas.");
                }                    
            }
        }
    }

    int Dado(int lado)
    {
        return Random.Range(1, lado + 1);
    }

}
