using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Application.Requests;

public record StoreAddressRequest(
        string Region,
        string City,
        string Street,
        string PostalCode
    );

public record UpdateAddressRequest(
        string? Region,
        string? City,
        string? Street,
        string? PostalCode
    );
