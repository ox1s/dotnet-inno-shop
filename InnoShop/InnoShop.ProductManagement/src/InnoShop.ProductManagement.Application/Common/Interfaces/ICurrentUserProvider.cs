using InnoShop.ProductManagement.Application.Common.Models;

namespace InnoShop.ProductManagement.Application.Common.Interfaces;

public interface ICurrentUserProvider
{
    CurrentUser GetCurrentUser();
}
