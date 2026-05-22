using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public class RegistrarAceiteTermoCommandHandler : IRequestHandler<RegistrarAceiteTermoCommand, int>
    {
        private readonly IAceiteTermoRepository _repository;

        public RegistrarAceiteTermoCommandHandler(IAceiteTermoRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(RegistrarAceiteTermoCommand request, CancellationToken cancellationToken)
        {
            var aceite = new AceiteTermo
            {
                UsuarioId = request.UsuarioId,
                VersaoPoliticaPrivacidade = request.VersaoPoliticaPrivacidade,
                VersaoTermosUso = request.VersaoTermosUso,
                Ip = request.Ip,
                UserAgent = request.UserAgent,
                DataAceite = DateTime.UtcNow,
                CriadoEm = DateTime.UtcNow
            };

            var resultado = await _repository.RegistrarAceiteAsync(aceite);
            return resultado.Id;
        }
    }
}
