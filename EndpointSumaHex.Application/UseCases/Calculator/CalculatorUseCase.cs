using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EndpointSumaHex.Application.DTOs;
using EndpointSumaHex.Application.Ports;

namespace EndpointSumaHex.Application.UseCases.Calculator
{
    public class CalculatorUseCase : ICalculatorUseCase
    {
        public Task<SumResult> SumAsync(SumRequest request)
        {
            var result = request.A + request.B;
            return Task.FromResult(new SumResult(result));
        }
    }
}
