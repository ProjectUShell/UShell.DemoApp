using System;

namespace CtExpert.Move2LayoutDescription {

  public class LayoutPartition {
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public LayoutPartition[] Children { get; set; } = Array.Empty<LayoutPartition>();
    public string[] Fields { get; set; } = Array.Empty<string>();
  }

  public class EntityLayout {
    public string EntityName { get; internal set; }
    public string DisplayLabel { get; set; } = "";
    public string DisplayLabelPlural { get; set; } = "";
    public string IdentityLabelPattern { get; set; } = "";
    public bool IsBlEntrypoint { get; set; } = false;
    public LayoutPartition[] Partitions { get; set; } = Array.Empty<LayoutPartition>();
    public string[] TableFields { get; set; } = Array.Empty<string>();
    public string[] DetailFields { get; set; } = Array.Empty<string>();
    public FieldLayout[] FieldLayouts { get; set; } = Array.Empty<FieldLayout>();

    public bool DislpayRemainingFields { get; set; } = true;

    //public FieldLayout FieldLayouts { get; set;}[] = [];
    //public ControlPreference controlPreference { get; set; };
  }
}