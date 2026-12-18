namespace BahiaTurismo.Services
{
    public delegate decimal CalculateDelegate(decimal precoOriginal);

    public static class DescontoService
    {
        public static decimal AplicarDescontoDezPorCento(decimal precoOriginal)
        {
            const decimal taxaDesconto = 0.10m;
            return precoOriginal - (precoOriginal * taxaDesconto);
        }
    }
}