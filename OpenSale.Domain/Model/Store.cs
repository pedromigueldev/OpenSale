
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Store(int Crt, PersonBase PersonBase);
