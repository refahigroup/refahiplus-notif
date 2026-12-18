using AutoMapper;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Refahi.Notif.Application.Contract.Dtos.Message.Commands;
using Refahi.Notif.Application.Contract.Dtos.Message.Validation;
using Refahi.Notif.Domain.Core.Utility;
using Refahi.Notif.Messages.NotifCenter;

namespace Refahi.Notif.Infrastructure.Consumer
{
    public class SendMessageConsumer :
        IConsumer<SendMessage>
    {
        readonly ILogger<SendMessageConsumer> _logger;
        readonly IMediator _mediator;
        readonly IMapper _mapper;
        readonly SendMessageRequestValidation _validator;
        public SendMessageConsumer(ILogger<SendMessageConsumer> logger, IMediator mediator, IMapper mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _mediator = mediator;
            _validator = new SendMessageRequestValidation();
        }
        public async Task Consume(ConsumeContext<SendMessage> context)
        {
            try
            {
                var message = _mapper.Map<SendMessageRequest>(context.Message);
                _logger.LogTrace("Processing message. MessageId={MessageId}", context.Message.Id);

                if (Validate(message))
                    await _mediator.Send(message);
                _logger.LogTrace("Finished processing message. MessageId={MessageId}", context.Message.Id);
            }
            catch (Exception ex)

            {
                _logger.LogError("Could not process message. MessageId={MessageId} ErrorType={ErrorType}", context.Message.Id, ex.GetType().Name);

                throw;
            }
        }

        private bool Validate(SendMessageRequest message)
        {
            var validateResult = _validator.Validate(message);
            if (!validateResult.IsValid)
                _logger.LogError("Invalid message. MessageId={MessageId}", message.Id);

            return validateResult.IsValid;
        }
    }
}
