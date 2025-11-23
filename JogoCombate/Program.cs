// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");



IPersonagem jogador1 = new Guerreiro("Garen", 690, 69, 38);
IPersonagem jogador2 = new Mago("Ryze", 645, 58, 22);


Console.WriteLine(" ------- a luta começou --------");
while (jogador1.vida > 0 && jogador2.vida > 0)
{

  //jogador 1 joga
  int ataque = jogador1.atacar();

  //jogador recebe o dano

  int danoRecebido = jogador2.recebeDano(ataque);

  // print do ataque e vida do jogador atacado


  Console.WriteLine("Jogador 1 causou " + danoRecebido + " pontos de dano");
  Console.WriteLine("agora o jogador 2 tem " + jogador2.vida + " pontos de vida");

  //jogador 2 joga
  int ataque2 = jogador2.atacar();

  //jogador recebe o dano

  int danoRecebido2 = jogador1.recebeDano(ataque);


  Console.WriteLine("Jogador 2 causou " + danoRecebido2 + " pontos de dano");
  Console.WriteLine("agora o jogador 1 tem " + jogador1.vida + " pontos de vida");


}

if (jogador1.vida > 0)
{
  Console.WriteLine("jogador 1 venceu");

}
else
{
  Console.WriteLine("jogador 2 venceu");
}

Console.WriteLine("vida final p1:  " + jogador1.vida + " pontos de vida");
Console.WriteLine("vida final p2 " + jogador2.vida + " pontos de vida");
