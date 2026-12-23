import {DocumentIcon} from '@sanity/icons/Document'
import {defineField, defineType} from 'sanity'

export const footer = defineType({
  name: 'footer',
  type: 'document',
  icon: DocumentIcon,
  fields: [
    defineField({
      name: 'text',
      type: 'text',
      rows: 3,
      validation: (rule) => rule.required(),
    }),
  ],
})
