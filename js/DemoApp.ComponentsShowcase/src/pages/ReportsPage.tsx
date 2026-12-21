import React, { useMemo, useState } from "react";
import { IDataSource, IWidgetHost } from "ushell-modulebase";
import {
  DataSourceChart,
  DataSourceChartPoint,
  DataSourceReportService,
  DataSourceTable,
  EmptyState,
  LocalStorageReportRepository,
  ReportDefinition,
  ReportManager1,
} from "ushell-common-components";
import Section from "../components/Section";

const euro = { type: "currency" as const, currency: "EUR" };
const reportRepository = new LocalStorageReportRepository("showcase.reports.cashTransactions");
const firstReport: ReportDefinition = {
  ...new ReportDefinition(),
  name: "Amount per month and kind",
  folder: "Cash",
  horizontal: true,
  groupBy: ["month(BookingDate)"],
  stackBy: ["Kind"],
  reportValues: ["sum(Amount)"],
  limit: 60,
};

/** Charts and reports over the FUSE-fx repositories of the depot module, evaluated in the browser. */
const ReportsPage: React.FC<{ host?: IWidgetHost }> = ({ host }) => {
  const transactions: IDataSource | null = useMemo(
    () => host?.tryGetDataSource("CashTransaction") ?? null,
    [host],
  );
  const persons: IDataSource | null = useMemo(
    () => host?.tryGetDataSource("Person") ?? null,
    [host],
  );
  const service = useMemo(
    () =>
      transactions && new DataSourceReportService(transactions, { dataSourceManager: host }),
    [host, transactions],
  );
  const [point, setPoint] = useState<DataSourceChartPoint | null>(null);

  if (!host || !service) {
    return (
      <EmptyState
        title="No depot data sources"
        description="The depot module (DepotManagement) is not part of the portfolio or its datastore failed to load."
      />
    );
  }

  return (
    <>
      <Section
        title="DataSourceChart: one line per chart"
        components={["DataSourceChart"]}
        description="Grouped and aggregated in the browser from the depot repositories; labels of enums and lookups come from the schema."
      >
        <DataSourceChart
          title="Cash volume per month"
          dataSource={transactions}
          dataSourceManager={host}
          type="line"
          groupBy="month(BookingDate)"
          value="sum(Amount)"
          format={euro}
          height={220}
        />
        <DataSourceChart
          title="Persons by nationality"
          dataSource={persons}
          dataSourceManager={host}
          type="donut"
          groupBy="NationalityId"
        />
      </Section>

      <Section
        title="From the number to the records"
        components={["DataSourceChart", "DataSourceTable"]}
        description="Click a bar: the point carries the filter of its records for the table."
      >
        <DataSourceChart
          title="Transactions by kind"
          dataSource={transactions}
          dataSourceManager={host}
          orientation="horizontal"
          groupBy="Kind"
          sortBy="^count(1)"
          valueLabels
          height={200}
          onSelect={setPoint}
        />
        {point && (
          <DataSourceTable
            aria-label={`Transactions: ${point.category}`}
            dataSource={transactions}
            dataSourceManager={host}
            filter={point.filter}
            defaultPageSize={5}
          />
        )}
      </Section>

      <Section
        title="ReportManager: users build their own reports"
        components={["ReportManager1", "DataSourceReportService", "LocalStorageReportRepository"]}
        description="Groups, values, chart and filter in the editor; saved in this browser. The backend needs no report service."
      >
        <div className="h-[36rem] overflow-hidden rounded-panel border border-border">
          <ReportManager1
            reportRepository={reportRepository}
            reportSerivce={service}
            initialReport={firstReport}
          />
        </div>
      </Section>
    </>
  );
};

export default ReportsPage;
