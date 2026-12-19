import React, { useState } from 'react'
import {
  Modal,
  showDialog2,
  showNotification,
  Tooltip,
  LoadingScreen,
  ErrorScreen,
  NotificationLevel,
} from 'ushell-common-components'
import Section, { DemoButton, Example, ValueView } from '../components/Section'

const levels: NotificationLevel[] = ['Info', 'Success', 'Warn', 'Error']

const OverlaysPage: React.FC = () => {
  const [modalOpen, setModalOpen] = useState(false)
  const [dialogResult, setDialogResult] = useState<string | null>(null)

  return (
    <>
      <h1 className='m-0 text-xl font-semibold'>Overlays &amp; Feedback</h1>

      <Section title='Modal' components={['Modal']}>
        <div>
          <DemoButton onClick={() => setModalOpen(true)}>Open modal</DemoButton>
        </div>
        {modalOpen && (
          <Modal title='Contract details' terminate={() => setModalOpen(false)}>
            <div className='flex flex-col gap-2 p-4'>
              <p className='m-0'>Modals host forms and detail views on top of the current workspace.</p>
              <div>
                <DemoButton onClick={() => setModalOpen(false)}>Close</DemoButton>
              </div>
            </div>
          </Modal>
        )}
      </Section>

      <Section title='Dialog' components={['showDialog2']} description='Asks for a decision and returns the result.'>
        <div>
          <DemoButton
            onClick={() =>
              showDialog2(
                'Delete contract?',
                ['Cancel', 'Ok'],
                <div className='p-2'>The contract and its history will be removed.</div>,
                (r) => setDialogResult(r),
              )
            }
          >
            Delete...
          </DemoButton>
        </div>
        <ValueView value={{ dialogResult }} />
      </Section>

      <Section title='Notification' components={['showNotification']}>
        <div className='flex flex-wrap gap-2'>
          {levels.map((l) => (
            <DemoButton key={l} onClick={() => showNotification(`${l}: the booking was processed`, l)}>
              {l}
            </DemoButton>
          ))}
        </div>
      </Section>

      <Section title='Tooltip' components={['Tooltip']}>
        <div>
          <span id='showcase-tooltip-target' className='cursor-help underline decoration-dotted'>
            Hover me
          </span>
          <Tooltip targetId='showcase-tooltip-target'>
            <div className='p-1 text-sm'>IBAN: international bank account number</div>
          </Tooltip>
        </div>
      </Section>

      <Section title='Loading & error states' components={['LoadingScreen', 'ErrorScreen']}>
        <div className='grid grid-cols-1 gap-4 md:grid-cols-2'>
          <Example label='LoadingScreen'>
            <div className='relative h-32'>
              <LoadingScreen message='Loading contracts...' />
            </div>
          </Example>
          <Example label='ErrorScreen'>
            <div className='relative h-32'>
              <ErrorScreen messages={['The contracts could not be loaded.', 'Server not reachable.']} />
            </div>
          </Example>
        </div>
      </Section>
    </>
  )
}

export default OverlaysPage
