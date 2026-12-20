import React, { useMemo, useState } from "react";
import { IDataSource, IWidgetHost } from "ushell-modulebase";
import {
  Alert,
  Button,
  DataSourceTable,
  DataSourceTableState,
  EmptyState,
} from "ushell-common-components";
import Section from "../components/Section";

/**
 * DataSourceTable against the real FUSE-fx repositories of the depot module (DepotManagement):
 * the data sources come from the shell (the datastore declared by the depot module), the showcase
 * itself declares none.
 */
const BindingPage: React.FC<{ host?: IWidgetHost }> = ({ host }) => {
  const persons: IDataSource | null = useMemo(
    () => host?.tryGetDataSource("Person") ?? null,
    [host],
  );
  const accounts: IDataSource | null = useMemo(
    () => host?.tryGetDataSource("Account") ?? null,
    [host],
  );
  const transactions: IDataSource | null = useMemo(
    () => host?.tryGetDataSource("CashTransaction") ?? null,
    [host],
  );
  const [person, setPerson] = useState<any>(null);
  const [info, setInfo] = useState<string>("");

  if (!host || !persons) {
    return (
      <EmptyState
        title="No depot data sources"
        description="The depot module (DepotManagement) is not part of the portfolio or its datastore failed to load."
      />
    );
  }

  // the accounts of the selected person: a fixed filter (the parent record)
  const accountFilter = person
    ? {
        matchAll: true,
        negate: false,
        subTree: [],
        predicates: [
          {
            fieldName: "PersonId",
            operator: "==",
            valueSerialized: JSON.stringify(person.id ?? person.Id),
          },
        ],
      }
    : null;

  return (
    <>
      <Section
        title="DataSourceTable: one line per repository"
        components={["DataSourceTable", "FilterBuilder", "SavedFilters"]}
        description="Persons of the depot module: columns, labels and the lookup Nationality from the FUSE-fx schema; paging, sorting, counting, column filters and search on the server. 'Filter' opens the FilterBuilder (AND / OR groups), 'Saved filters' stores filters per entity."
      >
        <DataSourceTable
          aria-label="Persons"
          dataSource={persons}
          dataSourceManager={host}
          advancedFilter
          savedFilters
          defaultPageSize={10}
          selectionMode="single"
          onSelectionChange={(_ids, records) => setPerson(records[0] ?? null)}
          storageKey="showcase.binding.persons"
          toolbar={(table: DataSourceTableState) => (
            <span className="text-sm opacity-70">
              {table.total} persons
              {table.usesBackendSearch ? " (repository search)" : ""}
            </span>
          )}
        />
      </Section>

      <Section
        title="Fixed filter: the accounts of the selected person"
        components={["DataSourceTable"]}
        description="filter = PersonId == <selected person>; the lookup column Person shows the label of the person."
      >
        {!person ? (
          <Alert level="info">Select a person above.</Alert>
        ) : (
          <DataSourceTable
            aria-label="Accounts of the person"
            dataSource={accounts}
            dataSourceManager={host}
            filter={accountFilter}
            exclude={["PersonId"]}
            defaultPageSize={5}
          />
        )}
      </Section>

      <Section
        title="Known values, decimals, dates, lookups"
        components={["DataSourceTable"]}
        description="Cash transactions: Kind is an enum (choice filter), Amount a decimal (range filter), BookingDate a date (range), Account a lookup (search in the accounts)."
      >
        <DataSourceTable
          aria-label="Cash transactions"
          dataSource={transactions}
          dataSourceManager={host}
          defaultPageSize={10}
          defaultSorting={[{ key: "BookingDate", descending: true }]}
          columns={[{ key: "Amount", type: "currency", currency: "EUR" }]}
          rowActions={(t: any) => [
            {
              label: "Show purpose",
              onClick: () => setInfo(t.purpose ?? t.Purpose ?? ""),
            },
          ]}
          toolbar={(table: DataSourceTableState) => (
            <Button size="small" variant="subtle" onClick={table.reload}>
              Reload
            </Button>
          )}
        />
        {info && <Alert level="info">{info}</Alert>}
      </Section>
    </>
  );
};

export default BindingPage;
