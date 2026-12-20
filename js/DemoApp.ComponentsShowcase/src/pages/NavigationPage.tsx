import React, { useState } from "react";
import {
  TabControl,
  TabItem,
  Accordion,
  AccordionMenu,
  Menu1,
  MenuItem,
  TreeView,
  TreeNode,
  MultiPanelLayout,
  KanbanBoard,
  Tabs,
  NavMenu,
  NavMenuItem,
  Breadcrumb,
  SearchInput,
  Pagination,
  TreeItem,
  Card,
  Toolbar,
  PageHeader,
  SplitPane,
  Divider,
  EmptyState,
  Skeleton,
  Button,
} from "ushell-common-components";
import Section, { Example, ValueView } from "../components/Section";

function node(id: string, name: string, children: TreeNode[] = []): TreeNode {
  return {
    id,
    name,
    type: children.length > 0 ? "folder" : "file",
    children,
    render: () => <span>{name}</span>,
  };
}

const orgTree: TreeNode[] = [
  node("hq", "Head Office", [
    node("fin", "Finance", [
      node("acc", "Accounting"),
      node("ctl", "Controlling"),
      node("tax", "Tax"),
    ]),
    node("hr", "Human Resources", [
      node("pay", "Payroll"),
      node("rec", "Recruiting"),
    ]),
    node("it", "IT"),
  ]),
  node("br", "Branches", [node("muc", "Munich"), node("ham", "Hamburg")]),
];

function menuItem(
  id: string,
  label: string,
  type: MenuItem["type"],
  children: MenuItem[] = [],
): MenuItem {
  return { id, label, type, children, selectable: type == "Command" };
}

const NavigationPage: React.FC = () => {
  const [selection, setSelection] = useState<{ [key: string]: any }>({});
  const select = (key: string) => (v: any) =>
    setSelection((old) => ({ ...old, [key]: v }));

  const [cards, setCards] = useState<any[]>([
    {
      id: 1,
      title: "Check payroll run 11/2026",
      status: "todo",
      priority: 1,
      tasks: [],
    },
    {
      id: 2,
      title: "Year-end tax report",
      status: "in-progress",
      priority: 2,
      tasks: [],
    },
    {
      id: 3,
      title: "Onboard new branch",
      status: "in-progress",
      priority: 3,
      tasks: [],
    },
    { id: 4, title: "Close Q3 books", status: "done", priority: 1, tasks: [] },
  ]);

  const tabs: TabItem[] = [
    {
      id: "general",
      tag: null,
      title: "General",
      canClose: false,
      renderMethod: () => (
        <div className="p-3">General data of the contract</div>
      ),
    },
    {
      id: "parties",
      tag: null,
      title: "Parties",
      canClose: false,
      renderMethod: () => (
        <div className="p-3">Policy holder, insured persons, beneficiaries</div>
      ),
    },
    {
      id: "history",
      tag: null,
      title: "History",
      canClose: true,
      renderMethod: () => <div className="p-3">Changes over time</div>,
    },
  ];

  return (
    <>
      <h1 className="m-0 text-xl font-semibold">Navigation &amp; Layout</h1>

      <DesignSystemNavigation />

      <DesignSystemLayout />

      <Section title="TabControl" components={["TabControl", "TabItem"]}>
        <div className="h-32">
          <TabControl
            tabItems={tabs}
            initialActiveTabIndex={0}
            onTabChange={(t) => select("tab")(t.id)}
            onTabClose={(t) => select("closedTab")(t.id)}
          />
        </div>
      </Section>

      <Section
        title="Accordion & AccordionMenu"
        components={["Accordion", "AccordionMenu"]}
      >
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
          <Example label="Accordion">
            <Accordion
              items={[
                {
                  id: "a",
                  label: "Personal data",
                  content: (
                    <div className="p-2">Name, birthday, nationality</div>
                  ),
                },
                {
                  id: "b",
                  label: "Bank accounts",
                  content: <div className="p-2">IBAN, currency, opened on</div>,
                },
                {
                  id: "c",
                  label: "Contracts",
                  content: (
                    <div className="p-2">
                      Insurance and investment contracts
                    </div>
                  ),
                },
              ]}
              onItemToggled={(id, open) => select("accordion")({ id, open })}
            />
          </Example>
          <Example label="AccordionMenu">
            <AccordionMenu
              initialSelectedItemKey="payroll"
              groups={{
                HR: {
                  items: [
                    {
                      key: "employees",
                      label: "Employees",
                      command: () => select("accordionMenu")("employees"),
                    },
                    {
                      key: "payroll",
                      label: "Payroll",
                      command: () => select("accordionMenu")("payroll"),
                    },
                  ],
                },
                Finance: {
                  items: [
                    {
                      key: "invoices",
                      label: "Invoices",
                      command: () => select("accordionMenu")("invoices"),
                    },
                    {
                      key: "ledger",
                      label: "General ledger",
                      command: () => select("accordionMenu")("ledger"),
                    },
                  ],
                },
              }}
            />
          </Example>
        </div>
      </Section>

      <Section title="Menu" components={["Menu1", "MenuItem"]}>
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
          <Example label="Horizontal">
            <Menu1
              direction="Horizontal"
              menuItems={[
                menuItem("file", "File", "Folder", [
                  {
                    ...menuItem("new", "New", "Command"),
                    command: () => select("menu")("new"),
                  },
                  {
                    ...menuItem("open", "Open", "Command"),
                    command: () => select("menu")("open"),
                  },
                ]),
                {
                  ...menuItem("help", "Help", "Command"),
                  command: () => select("menu")("help"),
                },
              ]}
            />
          </Example>
          <Example label="Vertical">
            <Menu1
              direction="Vertical"
              menuItems={[
                menuItem("reports", "Reports", "Group", [
                  {
                    ...menuItem("monthly", "Monthly report", "Command"),
                    command: () => select("menu")("monthly"),
                  },
                  {
                    ...menuItem("yearly", "Yearly report", "Command"),
                    command: () => select("menu")("yearly"),
                  },
                ]),
              ]}
            />
          </Example>
        </div>
      </Section>

      <Section title="TreeView" components={["TreeView", "TreeNode"]}>
        <TreeView
          nodes={orgTree}
          onNodeSelected={(n) => select("tree")(n.name)}
        />
      </Section>

      <Section
        title="MultiPanelLayout"
        components={["MultiPanelLayout"]}
        description="Main area with collapsible and resizable side panels - the layout of master-detail screens."
      >
        <div className="h-64 border border-gray-300 dark:border-gray-600">
          <MultiPanelLayout
            initialLeftPanelContent={
              <div className="p-2">Navigation / filters</div>
            }
            mainContent={<div className="p-2">Main content</div>}
            initialRightPanelContent={
              <div className="p-2">Details / properties</div>
            }
          />
        </div>
      </Section>

      <Section title="KanbanBoard" components={["KanbanBoard"]}>
        <div className="h-80">
          <KanbanBoard
            cards={cards}
            columnField="status"
            columnValues={["todo", "in-progress", "done"]}
            titleField="title"
            priorityField="priority"
            updateCard={(card) =>
              setCards((old) => old.map((c) => (c.id === card.id ? card : c)))
            }
          />
        </div>
      </Section>

      <ValueView value={selection} />
    </>
  );
};

export default NavigationPage;

const navItems: NavMenuItem[] = [
  {
    id: "contracts",
    type: "group",
    label: "Contracts",
    children: [
      { id: "policies", label: "Policies", badge: 4 },
      {
        id: "claims",
        label: "Claims",
        children: [
          { id: "open", label: "Open claims" },
          { id: "closed", label: "Closed claims" },
        ],
      },
    ],
  },
  { id: "reports", label: "Reports" },
];

const unitItems: TreeItem[] = [
  {
    id: "hq",
    label: "Head Office",
    children: [
      {
        id: "fin",
        label: "Finance",
        children: [
          { id: "acc", label: "Accounting" },
          { id: "tax", label: "Tax" },
        ],
      },
      { id: "hr", label: "Human Resources" },
    ],
  },
  { id: "br", label: "Branches", children: [{ id: "muc", label: "Munich" }] },
];

const DesignSystemNavigation: React.FC = () => {
  const [unit, setUnit] = useState<string | null>("fin");
  const [current, setCurrent] = useState("policies");
  const [query, setQuery] = useState("");
  const [page, setPage] = useState(1);
  return (
    <Section
      title="Design system navigation (new in 2.0)"
      components={[
        "Tabs",
        "NavMenu",
        "Breadcrumb",
        "SearchInput",
        "Pagination",
        "TreeView",
      ]}
      description="Keyboard: arrow keys in tabs and menus, Escape clears the search."
    >
      <Breadcrumb
        items={[
          { label: "Contracts", onClick: () => setCurrent("policies") },
          { label: "Policies" },
          { label: "P-2026-0042" },
        ]}
      />
      <Tabs
        aria-label="Contract"
        items={[
          {
            id: "general",
            label: "General",
            content: <div className="py-3 text-sm">General data</div>,
          },
          {
            id: "parties",
            label: "Parties",
            badge: 3,
            content: (
              <div className="py-3 text-sm">
                Policy holder and insured persons
              </div>
            ),
          },
          {
            id: "documents",
            label: "Documents",
            content: <div className="py-3 text-sm">Documents</div>,
          },
        ]}
      />
      <div className="flex flex-wrap items-start gap-6">
        <div className="w-60 rounded-panel border border-border p-2">
          <NavMenu
            aria-label="Contracts"
            items={navItems}
            value={current}
            onSelect={(id) => setCurrent(id)}
          />
        </div>
        <div className="flex flex-col gap-3">
          <SearchInput placeholder="Search contracts" onSearch={setQuery} />
          <Pagination
            page={page}
            onPageChange={setPage}
            total={480}
            pageSize={20}
          />
        </div>
        <div className="w-64 rounded-panel border border-border p-1">
          <TreeView
            aria-label="Org units"
            items={unitItems}
            value={unit}
            onSelect={setUnit}
            defaultExpanded={["hq"]}
          />
        </div>
      </div>
      <ValueView value={{ current, query, page, unit }} />
    </Section>
  );
};

const DesignSystemLayout: React.FC = () => {
  const [loading, setLoading] = useState(false);
  const [filterOpen, setFilterOpen] = useState(true);
  return (
    <Section
      title="Design system layout (new in 2.0)"
      components={[
        "PageHeader",
        "Toolbar",
        "SplitPane",
        "Card",
        "Divider",
        "EmptyState",
        "Skeleton",
      ]}
      description="Toolbar: arrow keys between commands, narrow the window to see the overflow menu. SplitPane: drag or arrow keys on the separator, Enter collapses."
    >
      <div className="overflow-hidden rounded-panel border border-border">
        <PageHeader
          breadcrumb={[
            { label: "Contracts", onClick: () => {} },
            { label: "Policies" },
          ]}
          title="Policies"
          description="480 contracts in the current portfolio"
          actions={
            <Button variant="primary" onClick={() => setLoading(!loading)}>
              {loading ? "Show content" : "Simulate loading"}
            </Button>
          }
        />
        <div className="border-b border-border px-2 py-1">
          <Toolbar
            aria-label="Policies"
            items={[
              { id: "new", label: "New", variant: "primary", priority: "high" },
              { id: "edit", label: "Edit" },
              { id: "copy", label: "Copy" },
              { id: "sep", type: "separator", label: "" },
              { id: "export", label: "Export", priority: "low" },
              { id: "print", label: "Print", priority: "low" },
            ]}
            endItems={[
              {
                id: "filter",
                label: "Filter",
                type: "toggle",
                pressed: filterOpen,
                onClick: () => setFilterOpen(!filterOpen),
              },
            ]}
          />
        </div>
        <div className="h-72">
          <SplitPane
            collapsible
            collapsed={!filterOpen}
            onCollapsedChange={(c) => setFilterOpen(!c)}
            collapsedLabel="Filter"
            defaultSize={220}
            storageKey="showcase.layout.split"
          >
            <div className="flex h-full flex-col gap-2 bg-surface-sunken p-3 text-sm">
              <span className="font-semibold">Filter</span>
              <Divider spacing="small" />
              <span className="text-fg-muted">Product, status, date ...</span>
            </div>
            <div className="grid h-full auto-rows-min grid-cols-2 gap-3 overflow-auto p-3">
              {loading ? (
                [0, 1, 2, 3].map((i) => (
                  <Card key={i}>
                    <Skeleton lines={3} />
                  </Card>
                ))
              ) : (
                <>
                  <Card
                    title="P-2026-0042"
                    description="Household · Anna Müller"
                  >
                    184,20 € per year
                  </Card>
                  <Card
                    title="P-2026-0043"
                    description="Liability · Jonas Weber"
                    variant="elevated"
                  >
                    96,00 € per year
                  </Card>
                  <div className="col-span-2">
                    <EmptyState
                      size="small"
                      kind="search"
                      title="No further contracts"
                      description="Change the filter to see more."
                      bordered
                    />
                  </div>
                </>
              )}
            </div>
          </SplitPane>
        </div>
      </div>
    </Section>
  );
};
