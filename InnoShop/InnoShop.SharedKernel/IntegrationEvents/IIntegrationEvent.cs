using System.Text.Json.Serialization;
using InnoShop.SharedKernel.IntegrationEvents.UserManagement;
using MediatR;

namespace InnoShop.SharedKernel.IntegrationEvents;

[JsonDerivedType(typeof(UserRegisteredIntegrationEvent), typeDiscriminator: nameof(UserRegisteredIntegrationEvent))]
[JsonDerivedType(typeof(PasswordResetRequestedIntegrationEvent), typeDiscriminator: nameof(PasswordResetRequestedIntegrationEvent))]
public interface IIntegrationEvent : INotification { }
