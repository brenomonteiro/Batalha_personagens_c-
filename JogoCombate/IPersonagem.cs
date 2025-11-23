public interface IPersonagem
{

  string nome { get; }
  int vida { get; set; }
  int ataque { get; }
  int defesa { get; }

  public int atacar();

  public int recebeDano(int dano);

}
