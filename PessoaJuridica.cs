namespace Mod09_Atividade02
{
    public class PessoaJuridica : Cliente
    {
        public string? CNPJ { get; set; }
        
        public override void PagarImposto(float valor)
        {
            Valor = valor;
            ValorImposto = Valor * 20 / 100;
            Total = Valor + ValorImposto;
        }
    }
}
