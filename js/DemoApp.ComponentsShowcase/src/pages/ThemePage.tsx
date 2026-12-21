import React, { useState } from "react";
import {
  applyUShellTheme,
  defaultUShellPrimaryColor,
  getAppliedUShellTheme,
  Icon,
  iconGroups,
  registerIcons,
  UShellDensity,
  ushellLooks,
  ushellPrimaryColors,
} from "ushell-common-components";
import Section from "../components/Section";

// an icon of this module: works by name here and in the menu of the shell
registerIcons({
  "showcase-hexagon": (
    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinejoin="round">
      <path d="M12 2.5 20.5 7.25v9.5L12 21.5l-8.5-4.75v-9.5z" />
    </svg>
  ),
});

/** semantic tokens of the U-Shell theme (Tailwind classes bg-<token>, text-<token>, border-<token>) */
const tokenGroups: { title: string; tokens: string[] }[] = [
  {
    title: "Surfaces",
    tokens: [
      "canvas",
      "surface",
      "surface-raised",
      "surface-sunken",
      "nav",
      "topbar",
      "hover",
      "selected",
    ],
  },
  {
    title: "Lines & text",
    tokens: [
      "border",
      "border-strong",
      "input",
      "input-border",
      "fg",
      "fg-muted",
      "fg-subtle",
    ],
  },
  {
    title: "Primary",
    tokens: [
      "primary",
      "primary-hover",
      "primary-active",
      "primary-subtle",
      "primary-text",
      "focus",
    ],
  },
  {
    title: "Status",
    tokens: [
      "success",
      "success-subtle",
      "warning",
      "warning-subtle",
      "danger",
      "danger-subtle",
      "info",
      "info-subtle",
    ],
  },
];

/** A small, realistic piece of an administrative UI - built only from the semantic tokens. */
const LookPreview: React.FC<{
  look: string;
  label: string;
  description: string;
  dark: boolean;
}> = ({ look, label, description, dark }) => {
  const [selected, setSelected] = useState(1);
  const rows = [
    { id: 1, name: "Anna Müller", dept: "Payroll", status: "Active" },
    { id: 2, name: "Ben Becker", dept: "Finance", status: "On leave" },
    { id: 3, name: "Clara Weber", dept: "HR", status: "Blocked" },
  ];
  const statusClass: { [s: string]: string } = {
    Active: "bg-success-subtle text-success",
    "On leave": "bg-warning-subtle text-warning",
    Blocked: "bg-danger-subtle text-danger",
  };
  return (
    <div
      data-ushell-look={look}
      className={`${dark ? "dark" : ""} rounded-panel border border-border bg-canvas p-panel text-fg`}
    >
      <div className="mb-3 flex items-baseline justify-between gap-2">
        <h3 className="m-0 text-base font-semibold">{label}</h3>
        <span className="text-xs text-fg-subtle">
          data-ushell-look="{look}"
        </span>
      </div>
      <p className="mb-3 mt-0 text-sm text-fg-muted">{description}</p>
      <div className="flex flex-col gap-gap rounded-panel bg-surface p-panel shadow-panel">
        <div className="flex flex-wrap items-end gap-gap">
          <label className="flex min-w-40 flex-1 flex-col gap-1 text-sm">
            <span className="text-fg-muted">Employee</span>
            <input
              className="ushell-input h-control px-control-x text-control outline-none focus:ushell-focus"
              defaultValue="Anna Müller"
            ></input>
          </label>
          <label className="flex min-w-32 flex-col gap-1 text-sm">
            <span className="text-fg-muted">Salary</span>
            <input
              className="ushell-input h-control px-control-x text-right text-control outline-none focus:ushell-focus"
              defaultValue="4,250.50"
            ></input>
          </label>
        </div>
        <div className="flex flex-wrap gap-gap">
          <button className="h-control rounded-control bg-primary px-control-x text-control text-primary-fg hover:bg-primary-hover active:bg-primary-active focus-visible:ushell-focus">
            Save
          </button>
          <button className="h-control rounded-control border border-border-strong bg-surface px-control-x text-control text-fg hover:bg-hover focus-visible:ushell-focus">
            Cancel
          </button>
          <button className="h-control rounded-control px-control-x text-control text-primary-text hover:bg-primary-subtle focus-visible:ushell-focus">
            More…
          </button>
        </div>
        <table className="w-full border-collapse text-control">
          <thead>
            <tr className="bg-surface-sunken text-left text-fg-muted">
              <th className="border-b border-border px-2 py-1 font-semibold">
                Name
              </th>
              <th className="border-b border-border px-2 py-1 font-semibold">
                Department
              </th>
              <th className="border-b border-border px-2 py-1 font-semibold">
                Status
              </th>
            </tr>
          </thead>
          <tbody>
            {rows.map((r) => (
              <tr
                key={r.id}
                onClick={() => setSelected(r.id)}
                className={`cursor-pointer ${
                  selected == r.id ? "bg-primary-subtle" : "hover:bg-hover"
                }`}
              >
                <td className="border-b border-border px-2 py-1">{r.name}</td>
                <td className="border-b border-border px-2 py-1 text-fg-muted">
                  {r.dept}
                </td>
                <td className="border-b border-border px-2 py-1">
                  <span
                    className={`rounded-control px-1.5 py-0.5 text-xs ${statusClass[r.status]}`}
                  >
                    {r.status}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

const ThemePage: React.FC = () => {
  const applied = getAppliedUShellTheme();
  const [darkPreview, setDarkPreview] = useState(false);
  const [primary, setPrimary] = useState(
    applied.primaryColor || defaultUShellPrimaryColor,
  );
  const [density, setDensity] = useState<UShellDensity>(
    applied.density || "normal",
  );

  function choosePrimary(color: string) {
    setPrimary(color);
    // preview only: the shell settings (cog wheel) store the user's choice
    applyUShellTheme({ primaryColor: color });
  }
  function chooseDensity(d: UShellDensity) {
    setDensity(d);
    applyUShellTheme({ density: d });
  }

  return (
    <>
      <Section
        title="Theme: looks, primary color, density"
        components={["applyUShellTheme", "ushellLooks", "ushellPrimaryColors"]}
        description="Four looks that differ only in design tokens (colors, radius, density, shadows, borders, font). The primary color and the density are independent of the look. Users choose them in the settings of the shell (cog wheel); a product sets defaults in its CI description (portfolio: ciDescriptionUrl)."
      >
        <div className="flex flex-wrap items-center gap-4 text-sm">
          <div className="flex items-center gap-1.5">
            <span className="mr-1">Primary</span>
            {ushellPrimaryColors.map((c) => (
              <button
                key={c.value}
                title={c.label}
                aria-label={c.label}
                aria-pressed={primary == c.value}
                onClick={() => choosePrimary(c.value)}
                className={`h-6 w-6 rounded-full border-2 ${
                  primary == c.value ? "border-fg" : "border-transparent"
                }`}
                style={{ backgroundColor: c.value }}
              ></button>
            ))}
            <input
              type="color"
              aria-label="Custom primary color"
              value={
                /^#[0-9a-f]{6}$/i.test(primary)
                  ? primary
                  : defaultUShellPrimaryColor
              }
              onChange={(e) => choosePrimary(e.target.value)}
              className="h-6 w-8 cursor-pointer"
            ></input>
          </div>
          <label className="flex items-center gap-1.5">
            <input
              type="checkbox"
              checked={density == "compact"}
              onChange={(e) =>
                chooseDensity(e.target.checked ? "compact" : "normal")
              }
            ></input>
            Compact density
          </label>
          <label className="flex items-center gap-1.5">
            <input
              type="checkbox"
              checked={darkPreview}
              onChange={(e) => setDarkPreview(e.target.checked)}
            ></input>
            Dark preview
          </label>
        </div>
        <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
          {ushellLooks.map((l) => (
            <LookPreview
              key={l.id}
              look={l.id}
              label={l.label}
              description={l.description}
              dark={darkPreview}
            ></LookPreview>
          ))}
        </div>
      </Section>

      <Section
        title="Semantic tokens"
        components={[]}
        description="Use these classes instead of fixed palette colors (bg-surface, text-fg-muted, border-border, bg-primary, ...). They follow look, primary color and dark mode by themselves - no dark: pairs needed. Sizes: h-control, px-control-x, rounded-control, rounded-panel, shadow-panel, shadow-overlay, p-panel, gap-gap, text-control; input frame: ushell-input; keyboard focus: ushell-focus."
      >
        {tokenGroups.map((g) => (
          <div key={g.title} className="flex flex-col gap-1">
            <span className="text-xs uppercase tracking-wide opacity-60">
              {g.title}
            </span>
            <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
              {g.tokens.map((t) => (
                <div key={t} className="flex items-center gap-2 text-xs">
                  <span
                    className="h-6 w-6 shrink-0 rounded-control border border-border"
                    style={{
                      backgroundColor: `var(--us-${t.replace("info", "primary")})`,
                    }}
                  ></span>
                  <code>{t}</code>
                </div>
              ))}
            </div>
          </div>
        ))}
      </Section>
      <Section
        title="Icons"
        components={["Icon", "registerIcons"]}
        description="One set by name, also for iconKey and iconName in module.json (fa-... names work too). The last one is registered by this module."
      >
        <div className="flex flex-wrap gap-3">
          {Object.values(iconGroups)
            .flatMap((g) => Object.keys(g))
            .concat("showcase-hexagon")
            .map((name) => (
              <span key={name} title={name}>
                <Icon name={name} size="large" />
              </span>
            ))}
        </div>
      </Section>
    </>
  );
};

export default ThemePage;
