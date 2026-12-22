using System;
using Ticket.Domain.Enums;

namespace Ticket.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; private set; } //Identificado Único
        public string Title { get; private set; } // Título do chamado
        public string Description { get; private set; } //Descrição do problema
        public TicketPriority Priority { get; private set; } //Prioridade do chamado
        public TicketStatus Status { get; private set; } //Status do chamado
        public DateTime CreatedAt { get; private set; } //Data de criação do chamado
        public Guid RequesterId { get; private set; } //Identificador do usuário que solicitou o chamado


        // Utilizado exclusivamente pelo Entity Framework Core
        private Ticket()
        {
            Title = null!;
            Description = null!;
        }


        public Ticket(string title, string description, TicketPriority priority, Guid requesterId)
        {

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("O Título do chamado é obrigatório");
            }
            else if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("A Descrição do chamado é obrigatória");
            }
            else if (!Enum.IsDefined(typeof(TicketPriority), priority))
            {
                throw new ArgumentOutOfRangeException(nameof(priority), "Prioridade inválida.");
            }
            else if (requesterId == Guid.Empty)
            {
                throw new ArgumentException("O Id não pode ser nulo/vazio. ");
            }

            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Priority = priority;
            Status = TicketStatus.Open;
            CreatedAt = DateTime.UtcNow;
            RequesterId = requesterId;
        }

        public void StartProgress()
        {
            if (Status != TicketStatus.Open)
            {
                throw new InvalidOperationException("O chamado precisa estar aberto.");
            }

            Status = TicketStatus.InProgress;
        }

        public void Resolve()
        {
            if (Status != TicketStatus.InProgress)
            {
                throw new InvalidOperationException("O pedido deve estar em progresso para ser considerado resolvido.");
            }

            Status = TicketStatus.Resolved;
        }

        public void Close()
        {
            if (Status != TicketStatus.Resolved)
            {
                throw new InvalidOperationException("O status do ticket deve estar como resolvido.");
            }
            Status = TicketStatus.Closed;
        }

        public void ChangePriority(TicketPriority newPriority)
        {
            if (Status != TicketStatus.Open && Status != TicketStatus.InProgress)
            {
                throw new InvalidOperationException("O status deve ser Aberto ou Em Progresso para que você possa mudar a prioridade!");
            }
            
            if (!Enum.IsDefined(typeof(TicketPriority), newPriority))
            {
                throw new ArgumentOutOfRangeException(nameof(newPriority), "O valor está incorreto, confira os valores disponíveis do Enum.");
            }

            Priority = newPriority;
        }
    }



}
