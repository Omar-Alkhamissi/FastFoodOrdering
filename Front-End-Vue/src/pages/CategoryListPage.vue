<template>
  <div class="text-center">
    <div class="text-h2 q-mt-lg">Categories</div>

    <div class="status q-mt-md text-subtitle2 text-negative" text-color="red">
      {{ state.status }}
    </div>

    <q-select
      class="q-mt-lg q-ml-lg"
      v-if="state.categories.length > 0"
      style="width: 50vw; margin-bottom: 4vh; background-color: #fff"
      :option-value="'id'"
      :option-label="'name'"
      :options="state.categories"
      label="Select a Category"
      v-model="state.selectedCategoryId"
      @update:model-value="getMenuitems()"
      emit-value
      map-options
    />

    <div class="text-h6 text-bold text-center text-primary" v-if="state.menuitems.length > 0">
      {{ state.selectedCategory.name }} ITEMS
    </div>

    <q-scroll-area style="height: 55vh">
      <q-card class="q-ma-md">
        <q-list separator>
          <q-item
            clickable
            v-for="item in state.menuitems"
            :key="item.id"
            @click="selectMenuItem(item.id)"
          >
            <q-item-section avatar>
              <q-avatar>
                <img :src="`img/burger.jpg`" />
              </q-avatar>
            </q-item-section>

            <q-item-section class="text-left">
              {{ item.description }}
            </q-item-section>
          </q-item>
        </q-list>
      </q-card>

      <q-dialog v-model="state.itemSelected" transition-show="rotate" transition-hide="rotate">
        <q-card>
          <q-card-actions align="right">
            <q-btn flat label="X" color="primary" v-close-popup class="text-h5" />
          </q-card-actions>

          <q-card-section>
            <div class="text-subtitle2 text-center">
              {{ state.selectedMenuItem.description }}
            </div>
          </q-card-section>

          <q-card-section class="row justify-center">
            <q-avatar size="100px">
              <img src="img/burger.jpg" />
            </q-avatar>
          </q-card-section>

          <q-card-section class="text-center">
            <q-chip icon="bookmark" color="primary" text-color="white">
              Nutritional Info
              <q-tooltip
                transition-show="flip-right"
                transition-hide="flip-left"
                text-color="white"
              >
                <table
                  style="
                    border-collapse: collapse;
                    width: 100%;
                    color: white;
                    border: 3px solid white;
                  "
                >
                  <tbody>
                    <!-- Row 1: Protein, Calories, Carbs -->
                    <tr>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Protein {{ state.selectedMenuItem.protein }} gm
                      </td>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Calories {{ state.selectedMenuItem.calories }}
                      </td>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Carbs {{ state.selectedMenuItem.carbs }}
                      </td>
                    </tr>
                    <!-- Row 2: Fibre, Choles., Salt -->
                    <tr>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Fibre {{ state.selectedMenuItem.fibre }} gm
                      </td>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Choles. {{ state.selectedMenuItem.cholesterol }} mg
                      </td>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Salt {{ state.selectedMenuItem.salt }} mg
                      </td>
                    </tr>
                    <!-- Row 3: Fat, Sugar, (empty) -->
                    <tr>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Fat {{ state.selectedMenuItem.fat }} gm
                      </td>
                      <td style="padding: 8px; font-weight: bold; text-align: left; width: 33%">
                        Sugar {{ state.selectedMenuItem.sugar }} gm
                      </td>
                      <td style="padding: 8px; text-align: left; width: 33%">
                        <!-- Empty cell for alignment -->
                      </td>
                    </tr>
                  </tbody>
                </table>
              </q-tooltip>
            </q-chip>
          </q-card-section>

          <q-card-section class="text-center">
            <div class="row justify-center items-start q-col-gutter-md q-mb-md">
              <div class="col-auto">
                <div class="column items-center">
                  <q-input
                    v-model.number="state.qty"
                    type="number"
                    filled
                    dense
                    class="qty-input"
                    input-class="text-center"
                  />
                  <div class="text-caption text-grey-6 q-mt-xs">Qty</div>
                </div>
              </div>

              <div class="col-auto">
                <q-btn
                  class="add-btn"
                  color="primary"
                  label="ADD TO TRAY"
                  :disable="state.qty <= 0"
                  @click="addToTray"
                />
              </div>
            </div>

            <q-btn flat label="VIEW TRAY" @click="viewTray" color="primary" />
          </q-card-section>

          <q-card-section class="text-center text-positive">
            {{ state.dialogStatus }}
          </q-card-section>
        </q-card>
      </q-dialog>
    </q-scroll-area>
  </div>
</template>

<script>
import { reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { fetcher } from 'src/utils/apiutil.js'

export default {
  setup() {
    const router = useRouter()

    const state = reactive({
      status: '',
      categories: [],
      menuitems: [],
      selectedCategory: {},
      selectedCategoryId: '',
      selectedMenuItem: {},
      dialogStatus: '',
      itemSelected: false,
      tray: [],
      qty: 0,
    })

    const loadCategories = async () => {
      state.status = 'Loading categories...'
      try {
        const data = await fetcher('Category')
        if (data.error) {
          state.status = data.error
        } else {
          state.categories = data
          state.status = `Loaded ${state.categories.length} categories`
        }
      } catch (err) {
        console.error(err)
        state.status = `Error: ${err.message}`
      }
    }

    const getMenuitems = async () => {
      state.selectedCategory = state.categories.find((c) => c.id === state.selectedCategoryId)
      state.status = `Finding menuitems for ${state.selectedCategory.name}...`
      try {
        const data = await fetcher(`Menuitem/${state.selectedCategory.id}`)
        if (data.error) {
          state.status = data.error
        } else {
          state.menuitems = data
          state.status = `Loaded ${state.menuitems.length} menu items`
        }
      } catch (err) {
        console.error(err)
        state.status = `Error: ${err.message}`
      }
    }

    const selectMenuItem = (id) => {
      state.selectedMenuItem = state.menuitems.find((i) => i.id === id)
      state.itemSelected = true
      state.dialogStatus = ''
      state.tray = JSON.parse(sessionStorage.getItem('tray') || '[]')
    }

    const addToTray = () => {
      const idx = state.tray.findIndex((i) => i.id === state.selectedMenuItem.id)
      if (state.qty > 0) {
        if (idx === -1) {
          state.tray.push({
            id: state.selectedMenuItem.id,
            qty: state.qty,
            item: state.selectedMenuItem,
          })
        } else {
          state.tray[idx].qty = state.qty
        }
        state.dialogStatus = `${state.qty} item(s) added`
      } else if (idx !== -1) {
        state.tray.splice(idx, 1)
        state.dialogStatus = 'item(s) removed'
      }
      sessionStorage.setItem('tray', JSON.stringify(state.tray))
      state.qty = 0
    }

    const viewTray = () => {
      router.push('tray')
    }

    onMounted(loadCategories)

    return {
      state,
      loadCategories,
      getMenuitems,
      selectMenuItem,
      addToTray,
      viewTray,
    }
  },
}
</script>

<style scoped>
  .qty-input { width: 88px; }         /* wider, consistent */
  .add-btn   { height: 40px; padding: 0 18px; } /* matches dense input height */
</style>