using System.ComponentModel;

namespace Allegory.Axiom.Setting;

[ImmutableObject(true)]
public sealed record SettingValueCacheItem(SettingValue? Value);