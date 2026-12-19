import React, { useMemo, useState } from 'react'
import { Table, TableColumn, Guifad, LocalStoreDataSourceManager } from 'ushell-common-components'
import Section, { ValueView } from '../components/Section'

const columns: TableColumn[] = [
  { label: 'Policy No.', fieldName: 'policyNo', fieldType: 'string', key: 'policyNo', sortable: true },
  { label: 'Holder', fieldName: 'holder', fieldType: 'string', key: 'holder', sortable: true },
  { label: 'Product', fieldName: 'product', fieldType: 'string', key: 'product', sortable: true },
  { label: 'Start', fieldName: 'start', fieldType: 'date', key: 'start', sortable: true },
  { label: 'Premium (EUR)', fieldName: 'premium', fieldType: 'decimal', key: 'premium', sortable: true },
]

const products: string[] = ['Life', 'Household', 'Liability', 'Car', 'Health']
const holders: string[] = ['Anna Müller', 'Ben Becker', 'Clara Weber', 'David Schmidt', 'Eva Hoffmann', 'Felix Meyer']
const records: any[] = Array.from({ length: 40 }, (_, i) => ({
  policyNo: `P-${(100231 + i * 7).toString()}`,
  holder: holders[i % holders.length],
  product: products[(i * 3) % products.length],
  start: `20${String(15 + (i % 11)).padStart(2, '0')}-${String((i % 12) + 1).padStart(2, '0')}-01`,
  premium: Math.round((25 + ((i * 37) % 180) + (i % 3) * 0.5) * 100) / 100,
}))

function field(name: string, type: string, extra: any = {}): any {
  return {
    name,
    type,
    maxLength: 0,
    summary: '',
    required: false,
    defaultValue: null,
    dbGeneratedIdentity: false,
    setabilityFlags: 7,
    contentConcern: null,
    identityLabel: false,
    filterable: 1,
    systemInternal: false,
    knownValueRangeName: null,
    ...extra,
  }
}

function entity(name: string, namePlural: string, fields: any[]): any {
  return {
    name,
    namePlural,
    inheritedEntityName: null,
    summary: '',
    isBlEntrypoint: true,
    primaryKeyIndexName: 'PrimaryKey',
    indices: [{ name: 'PrimaryKey', unique: true, memberFieldNames: ['Id'] }],
    fields,
  }
}

/** a small schema (normally delivered by a FUSE 'GetSchemaRoot') for guifad on local storage */
const localSchema: any = {
  descriptionFormat: 'v2.0',
  timestampUtc: '2026-12-19T00:00:00Z',
  semanticVersion: '1.0.0',
  designerData: '',
  knownValueRanges: [],
  entities: [
    entity('Department', 'Departments', [
      field('Id', 'Int32', { dbGeneratedIdentity: true }),
      field('Name', 'String', { required: true, identityLabel: true }),
      field('CostCenter', 'String'),
    ]),
    entity('Employee', 'Employees', [
      field('Id', 'Int32', { dbGeneratedIdentity: true }),
      field('LastName', 'String', { required: true, identityLabel: true }),
      field('FirstName', 'String'),
      field('EntryDate', 'DateTime'),
      field('Salary', 'Decimal'),
      field('DepartmentId', 'Int32', { required: true }),
    ]),
  ],
  relations: [
    {
      name: 'DepartmentEmployees',
      primaryEntityName: 'Department',
      foreignEntityName: 'Employee',
      foreignKeyIndexName: 'DepartmentId',
      isLookupRelation: false,
      primaryEntityIsOptional: false,
      foreignEntityIsMultiple: true,
      primaryNavigationName: 'Department',
      foreignNavigationName: 'Employees',
      primaryNavigationSummary: '',
      foreignNavigationSummary: '',
      cascadeDelete: true,
    },
  ],
}

const DataPage: React.FC = () => {
  const [selectedRecords, setSelectedRecords] = useState<any[]>([])
  const dataSourceManager = useMemo(() => new LocalStoreDataSourceManager(localSchema, 'ushell-showcase'), [])

  return (
    <>
      <h1 className='m-0 text-xl font-semibold'>Data &amp; Tables</h1>

      <Section
        title='Table'
        components={['Table', 'TableColumn']}
        description='Plain table for client-side data: sorting, column filters, multi selection.'
      >
        <div className='h-96'>
          <Table
            columns={columns}
            records={records}
            useClientFilter
            selectedRecords={selectedRecords}
            onSelectedRecordsChange={setSelectedRecords}
          />
        </div>
        <ValueView value={{ selected: selectedRecords.map((r) => r.policyNo) }} />
      </Section>

      <Section
        title='Guifad on local data'
        components={['Guifad', 'LocalStoreDataSourceManager']}
        description='The generic list/editor/master-detail UI on a schema and data in the browser (localStorage) - the same UI that the depot module gets from its FUSE backend.'
      >
        <div className='h-[32rem] border border-gray-300 dark:border-gray-600'>
          <Guifad rootEntityName='Department' dataSourceManager={dataSourceManager} />
        </div>
      </Section>
    </>
  )
}

export default DataPage
