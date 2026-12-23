import {defineConfig, defineSingleton} from 'sanity'
import {structureTool} from 'sanity/structure'
import {visionTool} from '@sanity/vision'
import {schemaTypes} from './schemaTypes'

export default defineConfig({
  name: 'default',
  title: 'Galaxy',

  projectId: 'ofgxlp7n',
  dataset: 'production',

  plugins: [structureTool(), visionTool()],

  document: {
    singletons: [defineSingleton({documentId: 'homePage', schemaType: 'homePage'})],
  },

  schema: {
    types: schemaTypes,
  },
})
