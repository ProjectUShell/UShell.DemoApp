import React, { useMemo, useState } from "react";
import { IDataSource, IWidgetHost } from "ushell-modulebase";
import {
  Alert,
  Button,
  DataSourceForm,
  DataSourceTable,
  DataSourceTableState,
  EmptyState,
  showToast,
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
  // the form edits the selected person or a new one; a save reloads the table
  const [editNew, setEditNew] = useState<boolean>(false);
  const [reloadKey, setReloadKey] = useState<number>(0);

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
          reloadKey={reloadKey}
          toolbar={(table: DataSourceTableState) => (
            <span className="text-sm opacity-70">
              {table.total} persons
              {table.usesBackendSearch ? " (repository search)" : ""}
            </span>
          )}
        />
      </Section>

      <Section
        title="DataSourceForm: the selected person"
        components={["DataSourceForm", "LookupSelect"]}
        description="One line per record: fields, labels, the lookup Nationality, required fields and what can be changed come from the FUSE-fx schema; Save writes with AddOrUpdateEntity, server errors appear at the field. 'New person' starts an empty record."
      >
        <div className="flex gap-2">
          <Button size="small" variant="secondary" onClick={() => setEditNew(true)}>
            New person
          </Button>
        </div>
        {!person && !editNew ? (
          <Alert level="info">Select a person above or start a new one.</Alert>
        ) : (
          <DataSourceForm
            aria-label={editNew ? "New person" : "Person"}
            dataSource={persons}
            dataSourceManager={host}
            recordKey={editNew ? undefined : (person?.id ?? person?.Id)}
            sectionsAs="plain"
            onCancel={editNew ? () => setEditNew(false) : undefined}
            onSaved={(p: any, wasNew: boolean) => {
              showToast({
                level: "success",
                title: wasNew ? "Person created" : "Person saved",
                message: `${p.firstName ?? p.FirstName ?? ""} ${p.lastName ?? p.LastName ?? ""}`,
              });
              setEditNew(false);
              setReloadKey((n) => n + 1);
            }}
          />
        )}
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
        title="Edit selected (mass edit)"
        components={["DataSourceTable", "MassEditDialog"]}
        description="Select accounts, then 'Edit selected': the chosen fields are set in all selected records - with the FUSE-fx mass update when the repository reports supportsMassupdate, otherwise record by record."
      >
        <DataSourceTable
          aria-label="Accounts"
          dataSource={accounts}
          dataSourceManager={host}
          defaultPageSize={8}
          selectionMode="multiple"
          massEdit
        />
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
