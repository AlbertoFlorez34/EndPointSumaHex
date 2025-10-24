using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EndpointSumaHex.Application.DTOs;

namespace EndpointSumaHex.Application.Ports
{
    public interface ICalculatorUseCase
    {
        Task<SumResult> SumAsync(SumRequest request);
    }
}
