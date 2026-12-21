import React, { useMemo, useState } from 'react'
import { IDataSource } from 'ushell-modulebase'
import { Button, DataSourceImport, ImportField, ImportWizard } from 'ushell-common-components'
import Section, { ValueView } from '../components/Section'
import { ShowcasePageProps } from '../widgets/ShowcaseWidget'

/** typical mistakes: date that does not exist, missing name, unknown nation, repeated row, text instead of a number */
const personsCsv = `Vorname;Nachname;E-Mail;Geburtsdatum;Nationalität;Telefon
Anna;Import-Muster;anna.import@example.com;24.12.1985;Germany;+49 228 1234
Bernd;Import-Beispiel;bernd.import@example.com;31.02.1990;Austria;+43 1 5678
;Import-Ohnevorname;ohne.import@example.com;01.05.1979;Atlantis;+49 30 9999
Anna;Import-Muster;anna.import@example.com;24.12.1985;Germany;+49 228 1234
`
const costsCsv = `Kostenstelle;Betrag;Buchungstag;Bezahlt
4711;1.250,50;31.01.2026;ja
4712;viel;01.02.2026;nein
4713;-75,00;28.02.2026;vielleicht
`
const personAliases = [
  { name: 'FirstName', aliases: ['Vorname'] },
  { name: 'LastName', aliases: ['Nachname'] },
  { name: 'Email', aliases: ['E-Mail', 'Mail'] },
  { name: 'DateOfBirth', aliases: ['Geburtsdatum'] },
  { name: 'NationalityId', aliases: ['Nationalität'] },
  { name: 'PhoneNumber', aliases: ['Telefon'] },
]
const costFields: ImportField[] = [
  { name: 'costCenter', label: 'Cost center', required: true, aliases: ['Kostenstelle'] },
  { name: 'amount', label: 'Amount', kind: 'number', required: true, aliases: ['Betrag'] },
  { name: 'date', label: 'Date', kind: 'date', aliases: ['Buchungstag'] },
  { name: 'paid', label: 'Paid', kind: 'boolean', aliases: ['Bezahlt'] },
]

const Sample: React.FC<{ text: string; onFile: (file: File) => void }> = ({ text, onFile }) => (
  <div>
    <Button size='small' onClick={() => onFile(new File([text], 'sample.csv'))}>
      Use a sample file with mistakes
    </Button>
  </div>
)

/** Import of CSV and Excel files, into a repository and into an own function. */
const ImportPage: React.FC<ShowcasePageProps> = ({ host }) => {
  const persons: IDataSource | null = useMemo(() => host?.tryGetDataSource('Person') ?? null, [host])
  const [personFile, setPersonFile] = useState<File | null>(null)
  const [costFile, setCostFile] = useState<File | null>(null)
  const [costs, setCosts] = useState<object[]>([])
  return (
    <>
      <h1 className='text-lg font-semibold'>Import</h1>
      {persons ? (
        <Section
          title='Persons of the depot module'
          components={['DataSourceImport']}
          description='Fields, checks and references come from the schema of the FUSE-fx repository. "Import" really saves the persons.'
        >
          <Sample text={personsCsv} onFile={setPersonFile} />
          <DataSourceImport
            file={personFile}
            dataSource={persons}
            dataSourceManager={host}
            fields={personAliases}
            keyFields={['Email']}
            allowUpdate
          />
        </Section>
      ) : (
        <p className='text-sm opacity-80'>The depot module is not loaded: no repository to import into.</p>
      )}
      <Section
        title='Own fields and own function'
        components={['ImportWizard']}
        description='Without a repository: the rows only appear below.'
      >
        <Sample text={costsCsv} onFile={setCostFile} />
        <ImportWizard
          file={costFile}
          fields={costFields}
          keyFields={['costCenter']}
          saveRow={(row) => setCosts((c) => [...c, row.values])}
        />
        {costs.length > 0 && <ValueView value={costs} />}
      </Section>
    </>
  )
}

export default ImportPage
