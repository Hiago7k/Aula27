namespace Aula27
{
    public class Cake
    {
        public string Flavor;
        public string Filling;
        public string Coverage;
        public int Layers;
        public string Size;


        public Cake(string flavor, string filling, string coverage, int layers, string size)  // Criando Construtor
        {       // Nesse segundo cenario vamos passar parametros para o cosntrutor que o usuario ira passar
            Flavor = flavor;
            Filling = filling; // Ai substituimos o valor padrao pelos valores que o  usuario escolher
            Coverage = coverage;
            Layers = layers;
            Size = size;
        }
    }
}
