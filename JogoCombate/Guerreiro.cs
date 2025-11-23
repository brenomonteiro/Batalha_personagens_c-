public class Guerreiro : IPersonagem
{
  public string nome { get; set; }
  public int vida { get; set; }

  public int ataque { get; set; }

  public int defesa { get; set; }
  public Guerreiro(string nome, int vida, int ataque, int defesa)
  {
    this.nome = nome;
    this.vida = vida;
    this.ataque = ataque;
    this.defesa = defesa;
  }

  public int atacar()
  {
    Random random = new Random();
    double variacao = random.NextDouble() * 0.6 + 0.7;

    return (int)(ataque * variacao);
  }

  public int recebeDano(int dano)
  {
    int danoRecebido = dano - this.defesa;
    if (danoRecebido < 0)
      danoRecebido = 0;

    this.vida -= danoRecebido;
    return danoRecebido;
  }
}
