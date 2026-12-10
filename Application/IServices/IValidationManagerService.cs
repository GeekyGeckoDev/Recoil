using Domain.DomainRules;
using Shared.DTOs.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IValidationManagerService
    {
        Task<RuleResult> FinalValidationAsync(UserRegistrationDto registrationDto);
    }
}
