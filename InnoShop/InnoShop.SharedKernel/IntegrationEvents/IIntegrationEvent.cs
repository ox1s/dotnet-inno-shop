using System.Text.Json.Serialization;
using MediatR;

using InnoShop.SharedKernel.IntegrationEvents.UserManagement;

namespace InnoShop.SharedKernel.IntegrationEvents;

[JsonDerivedType(typeof(UserRegisteredIntegrationEvent), typeDiscriminator: nameof(UserRegisteredIntegrationEvent))]
[JsonDerivedType(typeof(PasswordResetRequestedIntegrationEvent), typeDiscriminator: nameof(PasswordResetRequestedIntegrationEvent))]
public interface IIntegrationEvent : INotification { }