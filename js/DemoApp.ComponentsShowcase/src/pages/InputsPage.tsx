import React, { useState } from 'react'
import {
  InputField,
  DropdownSelect,
  DropdownMultiSelect,
  MultiSelect,
  MultiButton,
  DropdownButton,
  SearchBar,
  Option,
} from 'ushell-common-components'
import Section, { DemoButton, Example, ValueView } from '../components/Section'

const countries: Option[] = [
  { label: 'Austria', value: 'AT' },
  { label: 'Belgium', value: 'BE' },
  { label: 'France', value: 'FR' },
  { label: 'Germany', value: 'DE' },
  { label: 'Italy', value: 'IT' },
  { label: 'Netherlands', value: 'NL' },
  { label: 'Spain', value: 'ES' },
  { label: 'Switzerland', value: 'CH' },
]

const InputsPage: React.FC = () => {
  const [values, setValues] = useState<{ [key: string]: any }>({
    name: 'Anna Müller',
    birthday: '1990-07-25',
    children: 2,
    salary: 4250.5,
    active: true,
    notes: '',
    id: '',
  })
  const set = (key: string) => (v: any) => setValues((old) => ({ ...old, [key]: v }))

  const [country, setCountry] = useState<Option | null>(countries[3])
  const [multiCountries, setMultiCountries] = useState<Option[]>([countries[0], countries[3]])
  const [checked, setChecked] = useState<any[]>(['FR'])
  const [searchText, setSearchText] = useState('')
  const [lastAction, setLastAction] = useState('')

  return (
    <>
      <h1 className='m-0 text-xl font-semibold'>Inputs &amp; Selection</h1>

      <Section
        title='InputField'
        components={['InputField']}
        description="One field for every FUSE field type ('inputType'); validation, units and decimals included."
      >
        <div className='grid grid-cols-1 gap-3 md:grid-cols-2'>
          <InputField label='Name' inputType='string' required initialValue={values.name} onValueChange={set('name')} />
          <InputField label='Birthday' inputType='DateTime' initialValue={values.birthday} onValueChange={set('birthday')} />
          <InputField label='Children' inputType='int32' initialValue={values.children} onValueChange={set('children')} />
          <InputField
            label='Monthly salary'
            inputType='decimal'
            unit='EUR'
            numberDecimals={2}
            initialValue={values.salary}
            onValueChange={set('salary')}
          />
          <InputField label='Active' inputType='bool' initialValue={values.active} onValueChange={set('active')} />
          <InputField label='Id' inputType='guid' initialValue={values.id} onValueChange={set('id')} />
          <InputField
            label='Notes'
            inputType='string'
            multiLine
            placeholder='multi line text'
            initialValue={values.notes}
            onValueChange={set('notes')}
          />
          <InputField label='Read only' inputType='string' readOnly initialValue='cannot be changed' onValueChange={() => {}} />
        </div>
        <ValueView value={values} />
      </Section>

      <Section
        title='Selection'
        components={['DropdownSelect', 'DropdownMultiSelect', 'MultiSelect']}
        description='Single and multiple selection with type-ahead filtering.'
      >
        <div className='grid grid-cols-1 gap-3 md:grid-cols-3'>
          <Example label='DropdownSelect'>
            <DropdownSelect options={countries} initialOption={country} onOptionSet={(o) => setCountry(o ?? null)} />
          </Example>
          <Example label='DropdownMultiSelect'>
            <DropdownMultiSelect
              options={countries}
              initialOptions={multiCountries}
              onOptionsSet={setMultiCountries}
              showSelectAllButton
            />
          </Example>
          <Example label='MultiSelect (checkboxes)'>
            <MultiSelect options={countries.slice(0, 4)} initialValues={checked} onSelectionChange={setChecked} />
          </Example>
        </div>
        <ValueView value={{ country: country?.value, multiCountries: multiCountries.map((c) => c.value), checked }} />
      </Section>

      <Section
        title='Buttons & search'
        components={['MultiButton', 'DropdownButton', 'SearchBar']}
      >
        <div className='flex flex-wrap items-start gap-6'>
          <Example label='MultiButton'>
            <MultiButton
              buttons={[
                { label: 'Save', onClick: () => setLastAction('Save') },
                { label: 'Save as draft', onClick: () => setLastAction('Save as draft') },
                { label: 'Save and close', onClick: () => setLastAction('Save and close') },
              ]}
            />
          </Example>
          <Example label='DropdownButton'>
            <DropdownButton buttonContent='More actions'>
              <div className='flex flex-col gap-1 p-2'>
                <DemoButton onClick={() => setLastAction('Export')}>Export</DemoButton>
                <DemoButton onClick={() => setLastAction('Archive')}>Archive</DemoButton>
              </div>
            </DropdownButton>
          </Example>
          <Example label='SearchBar (Enter)'>
            <SearchBar onSearch={setSearchText} />
          </Example>
        </div>
        <ValueView value={{ lastAction, searchText }} />
      </Section>
    </>
  )
}

export default InputsPage
