import React, { useMemo, useState } from 'react'
import {
  AfsExplorer,
  AfsFileStore,
  Alert,
  DataSourceDocuments,
  DataSourceTable,
  FileInput,
  FormField,
  createAfsFileStore,
} from 'ushell-common-components'
import Section from '../components/Section'
import { ShowcasePageProps } from '../widgets/ShowcaseWidget'

const accept = '.pdf,.png,.jpg,.jpeg,.gif,.webp,.txt,.csv,.docx,.xlsx'
const maxSize = 25 * 1024 * 1024

/**
 * Documents of the depot module: descriptions in the FUSE-fx repository `PersonDocument`, contents in the
 * `IAfsRepository` behind 'depot/api/v1/files'.
 */
const DocumentsPage: React.FC<ShowcasePageProps> = ({ host, state }) => {
  const persons = useMemo(() => host?.tryGetDataSource('Person') ?? null, [host])
  const documents = useMemo(() => host?.tryGetDataSource('PersonDocument') ?? null, [host])
  const [person, setPerson] = useState<any>(null)
  const [files, setFiles] = useState<File[]>([])

  // the token of the logon, set by the module (see PrimaryUiTokenSourceBinder)
  const tokenSourceUid: string | undefined = state?.unitOfWork?.tokenSourceUid
  const stores = useMemo<{ contents: AfsFileStore; folder: AfsFileStore } | null>(() => {
    const depotUrl: string | null | undefined = host?.tryGetModuleBaseUrl('depot.People')
    if (!host || !depotUrl) return null
    const url: string = `${depotUrl.replace(/\/$/, '')}/api/v1/files`
    const service: object = host.createServiceProxy(url, tokenSourceUid ?? '')
    return {
      contents: createAfsFileStore(service),
      folder: createAfsFileStore(service, { uniqueFolders: false }),
    }
  }, [host, tokenSourceUid])

  return (
    <>
      <h1 className='text-lg font-semibold'>Files & Documents</h1>
      {documents && persons && stores ? (
        <Section
          title='Documents of a record'
          components={['DataSourceDocuments', 'createAfsFileStore']}
          description='Select a person. The documents are records of a FUSE-fx repository, their contents are files behind the IAfsRepository of the depot module.'
        >
          <div className='flex flex-col gap-4'>
            <DataSourceTable
              aria-label='Persons'
              dataSource={persons}
              dataSourceManager={host}
              include={['LastName', 'FirstName', 'Email']}
              defaultPageSize={5}
              pageSizeOptions={[5, 10, 20]}
              activeId={person?.Id ?? person?.id}
              onRowClick={setPerson}
            />
            {person && (
              <DataSourceDocuments
                aria-label='Documents'
                dataSource={documents}
                dataSourceManager={host}
                store={stores.contents}
                parent={{ entityName: 'Person', record: person }}
                accept={accept}
                maxSize={maxSize}
                pasteAnywhere
              />
            )}
          </div>
        </Section>
      ) : (
        <Alert level='info'>The depot module is not available.</Alert>
      )}
      {stores && (
        <Section
          title='File explorer'
          components={['AfsExplorer']}
          description='The same repository without database, below the folder "Shared". Several files and folders at once, with the mouse, the menu or the keyboard.'
        >
          <AfsExplorer
            aria-label='Shared files'
            rootLabel='Shared'
            store={stores.folder}
            directory='Shared'
            accept={accept}
            maxSize={maxSize}
          />
        </Section>
      )}
      <Section
        title='Files in a form'
        components={['FileInput']}
        description='Nothing is uploaded: the files are the value of the field.'
      >
        <FormField label='Contract' className='max-w-xl' required>
          <FileInput value={files} onChange={setFiles} accept='.pdf' maxSize={maxSize} />
        </FormField>
      </Section>
    </>
  )
}

export default DocumentsPage
