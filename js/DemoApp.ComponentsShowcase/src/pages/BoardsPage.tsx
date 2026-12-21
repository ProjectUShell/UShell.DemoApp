import React, { useMemo } from "react";
import { IDataSource, IWidgetHost } from "ushell-modulebase";
import {
  Dashboard,
  DashboardCard,
  DataSourceChart,
  DataSourceKanban,
  DataSourceTable,
  EmptyState,
} from "ushell-common-components";
import Section from "../components/Section";

const euro = { type: "currency" as const, currency: "EUR" };

/** Kanban board and dashboard over the FUSE-fx repositories of the todo and depot modules. */
const BoardsPage: React.FC<{ host?: IWidgetHost }> = ({ host }) => {
  const [todos, transactions, persons]: (IDataSource | null)[] = useMemo(
    () =>
      ["TodoItem", "CashTransaction", "Person"].map((n) => host?.tryGetDataSource(n) ?? null),
    [host],
  );
  const cards: DashboardCard[] = useMemo(
    () => [
      {
        id: "volume",
        title: "Cash volume per month",
        width: 8,
        height: 4,
        minWidth: 4,
        minHeight: 3,
        content: (
          <DataSourceChart
            dataSource={transactions}
            dataSourceManager={host}
            type="line"
            groupBy="month(BookingDate)"
            value="sum(Amount)"
            format={euro}
            height="100%"
          />
        ),
      },
      {
        id: "kinds",
        title: "Transactions by kind",
        width: 4,
        height: 4,
        minHeight: 3,
        content: (
          <DataSourceChart
            dataSource={transactions}
            dataSourceManager={host}
            type="donut"
            groupBy="Kind"
            height="100%"
          />
        ),
      },
      {
        id: "latest",
        title: "Latest transactions",
        width: 12,
        height: 5,
        minWidth: 6,
        content: (
          <DataSourceTable
            aria-label="Latest transactions"
            dataSource={transactions}
            dataSourceManager={host}
            include={["BookingDate", "Kind", "Amount", "Purpose"]}
            defaultSorting={[{ key: "BookingDate", descending: true }]}
            defaultPageSize={5}
          />
        ),
      },
      {
        id: "nationality",
        title: "Persons by nationality",
        width: 6,
        height: 4,
        minHeight: 3,
        defaultHidden: true,
        content: (
          <DataSourceChart
            dataSource={persons}
            dataSourceManager={host}
            groupBy="NationalityId"
            orientation="horizontal"
            height="100%"
          />
        ),
      },
    ],
    [host, transactions, persons],
  );

  return (
    <>
      <Section
        title="Todos by priority"
        components={["DataSourceKanban"]}
        description="Drag a card, or focus it and press Space: the new priority is saved in the todo module."
      >
        {todos ? (
          <div className="h-96">
            <DataSourceKanban
              dataSource={todos}
              dataSourceManager={host}
              columnField="Priority"
              cardFields={["DueDate", "Done"]}
            />
          </div>
        ) : (
          <EmptyState
            title="No todo data source"
            description="The todo module is not part of the portfolio or its datastore failed to load."
          />
        )}
      </Section>

      <Section
        title="Your own dashboard"
        components={["Dashboard", "DataSourceChart", "DataSourceTable"]}
        description="'Customize' moves, resizes, removes and adds cards. The layout is stored in this browser."
      >
        {transactions ? (
          <Dashboard title="Depot" storageKey="showcase.depot" cards={cards} />
        ) : (
          <EmptyState
            title="No depot data sources"
            description="The depot module (DepotManagement) is not part of the portfolio or its datastore failed to load."
          />
        )}
      </Section>
    </>
  );
};

export default BoardsPage;
