namespace umfgcloud.programcaoiii.vendas.api.Entidades
{
    public sealed class Vendedor : AbstractEntidade
    {
        public string Nome { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string? Telefone { get; private set; }
        public DateTime DataCadastro { get; private set; } = DateTime.Now;

        private Vendedor() { }

        public Vendedor(string nome, string email, string? telefone)
        {
            if (string.IsNullOrWhiteSpace(nome) || nome.Length < 3)
                throw new ArgumentException("Nome deve ter ao menos 3 caracteres.");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Email inválido.");

            Nome = nome;
            Email = email;
            Telefone = telefone;
            DataCadastro = DateTime.Now;
        }

        public void Atualizar(string nome, string email, string? telefone)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
            AtualizarDataAtualizacao();
        }
    }
}