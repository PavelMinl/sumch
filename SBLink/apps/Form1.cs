using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace apps
{
    public partial class Body : Form
    {
        public Body()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var helper = new WordsChanger("aktper.docx");

            var items = new Dictionary<string, string>
            {
                {"<CS7>", textBox21.Text },
                {"<CS4>", textBox22.Text },
                {"<EU54>", textBox25.Text },
                {"<SB125>", textBox55.Text },
                {"<AC227>", textBox56.Text },
                {"<CM244>", textBox48.Text },
                {"<PU238>", textBox49.Text },
                {"<PU239240>", textBox50.Text },
                {"<U235>", textBox51.Text },
                {"<U238>", textBox52.Text },
                {"<RA226>", textBox57.Text },
                {"<TH232>", textBox53.Text },
                {"<NP237>", textBox54.Text },
                {"<EU55>", textBox37.Text },
                {"<CO6>", textBox39.Text },
                {"<SR9>", textBox24.Text },
                {"<Y9>", textBox23.Text },
                {"<HPK>", textBox42.Text },
                {"<AM41>", textBox20.Text },
                {"<AM43>", textBox26.Text },
                {"<CM43>", textBox36.Text },
                {"<PU41>", textBox38.Text },
                {"<RA223>", textBox47.Text },
                {"<H3>", textBox28.Text },
                {"<V>", textBox8.Text },
                {"<CD>", textBox9.Text },
                {"<PH>", textBox10.Text },
                {"<NUMBER>", textBox19.Text },
                {"<DATE>", dateTimePicker1.Value.ToString("dd MMMM yyyy г.") },
                {"<DATEA>", dateTimePicker1.Value.ToString("dd.MM.yy г.") },
                {"<AL>", textBox18.Text },
                {"<BE>", textBox11.Text },
                {"<SH3>", textBox12.Text },

            };
            helper.Process(items, chkShowPreview.Checked);
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var volume = Convert.ToDouble(textBox8.Text);

            var am241 = Convert.ToDouble(textBox20.Text);
            var cs137 = Convert.ToDouble(textBox21.Text);
            var cs134 = Convert.ToDouble(textBox22.Text);
            var eu154 = Convert.ToDouble(textBox25.Text);
            var sr90 = Convert.ToDouble(textBox24.Text);
            var y90 = Convert.ToDouble(textBox23.Text);
            var h3 = Convert.ToDouble(textBox28.Text);
            var am243 = Convert.ToDouble(textBox26.Text);
            var cm243 = Convert.ToDouble(textBox36.Text);
            var pu241 = Convert.ToDouble(textBox38.Text);
            var co6 = Convert.ToDouble(textBox39.Text);
            var eu55 = Convert.ToDouble(textBox37.Text);
            var ra223 = Convert.ToDouble(textBox47.Text);
            var sb125 = Convert.ToDouble(textBox55.Text);
            var ac227 = Convert.ToDouble(textBox56.Text);
            var cm244 = Convert.ToDouble(textBox48.Text);
            var pu238 = Convert.ToDouble(textBox49.Text);
            var pu239240 = Convert.ToDouble(textBox50.Text);
            var u235 = Convert.ToDouble(textBox51.Text);
            var u238 = Convert.ToDouble(textBox52.Text);
            var ra226 = Convert.ToDouble(textBox57.Text);
            var th232 = Convert.ToDouble(textBox53.Text);
            var np237 = Convert.ToDouble(textBox54.Text);



            double ydam241 = (am241 / 1000);
            double ydcs137 = (cs137 / 1000);
            double ydcs134 = (cs134 / 1000);
            double ydeu154 = (eu154 / 1000);
            double ydsr90 = (sr90 / 1000);
            double ydy90 = (y90 / 1000);
            double ydh3 = (h3 / 1000);
            double ydam243 = (am243 / 1000);
            double ydcm243 = (cm243 / 1000);
            double ydpu241 = (pu241 / 1000);
            double ydco6 = (co6 / 1000);
            double ydeu55 = (eu55 / 1000);
            double yra223 = (ra223 / 1000);
            double ysb125 = (sb125 / 1000);
            double yac227 = (ac227 / 1000);
            double ycm244 = (cm244 / 1000);
            double ypu238 = (pu238 / 1000);
            double ypu239240 = (pu239240 / 1000);
            double yu235 = (u235 / 1000);
            double yu238 = (u238 / 1000);
            double yra226 = (ra226 / 1000);
            double yth232 = (th232 / 1000);
            double ynp237 = (np237 / 1000);

            double amSum = (ydam241 * volume * 1000000);
            double cs7Sum = (ydcs137 * volume * 1000000);
            double cs4Sum = (ydcs134 * volume * 1000000);
            double euSum = (ydeu154 * volume * 1000000);
            double srSum = (ydsr90 * volume * 1000000);
            double ySum = (ydy90 * volume * 1000000);
            double hSum = (ydh3 * volume * 1000000);
            double am243Sum = (ydam243 * volume * 1000000);
            double cm243Sum = (ydcm243 * volume * 1000000);
            double pu241Sum = (ydpu241 * volume * 1000000);
            double co6Sum = (ydco6 * volume * 1000000);
            double eu55Sum = (ydeu55 * volume * 1000000);
            double ra223Sum = (yra223 * volume * 1000000);
            double sb125Sum = (ysb125 * volume * 1000000);
            double ac227Sum = (yac227 * volume * 1000000);
            double cm244Sum = (ycm244 * volume * 1000000);
            double pu238Sum = (ypu238 * volume * 1000000);
            double pu239240Sum = (ypu239240 * volume * 1000000);
            double u235Sum = (yu235 * volume * 1000000);
            double u238Sum = (yu238 * volume * 1000000);
            double ra226Sum = (yra226 * volume * 1000000);
            double th232Sum = (yth232 * volume * 1000000);
            double np237Sum = (ynp237 * volume * 1000000);

            double sumbe = (cs4Sum + cs7Sum + euSum + srSum + ySum + co6Sum + eu55Sum + sb125Sum + ac227Sum);
            double sumal = (amSum + am243Sum + cm243Sum + pu241Sum + ra223Sum + cm244Sum + pu238Sum + pu239240Sum + u235Sum + u238Sum + ra226Sum + th232Sum + np237Sum);
            double sumt = (hSum);




            textBox18.Text = string.Format("{0:#.#0E+00}", sumal);
            textBox11.Text = string.Format("{0:#.#0E+00}", sumbe);
            textBox12.Text = string.Format("{0:#.#0E+00}", sumt);


        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void label40_Click(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var volume = Convert.ToDouble(textBox34.Text);
            var am241 = Convert.ToDouble(textBox7.Text);
            var cs137 = Convert.ToDouble(textBox6.Text);
            var cs134 = Convert.ToDouble(textBox5.Text);
            var eu154 = Convert.ToDouble(textBox4.Text);
            var sr90 = Convert.ToDouble(textBox3.Text);
            var y90 = Convert.ToDouble(textBox2.Text);
            var h3 = Convert.ToDouble(textBox1.Text);



            double ydam241 = (am241 / 1000);
            double ydcs137 = (cs137 / 1000);
            double ydcs134 = (cs134 / 1000);
            double ydeu154 = (eu154 / 1000);
            double ydsr90 = (sr90 / 1000);
            double ydy90 = (y90 / 1000);
            double ydh3 = (h3 / 1000);

            double amSum = (ydam241 * volume * 1000000);
            double cs7Sum = (ydcs137 * volume * 1000000);
            double cs4Sum = (ydcs134 * volume * 1000000);
            double euSum = (ydeu154 * volume * 1000000);
            double srSum = (ydsr90 * volume * 1000000);
            double ySum = (ydy90 * volume * 1000000);
            double hSum = (ydh3 * volume * 1000000);
            double sum = (amSum + cs4Sum + cs7Sum + euSum + srSum + ySum + hSum);

            textBox46.Text = string.Format("{0:#.#0E+00}", ydam241);
            textBox35.Text = string.Format("{0:#.#0E+00}", ydcs137);
            textBox40.Text = string.Format("{0:#.#0E+00}", ydcs134);
            textBox45.Text = string.Format("{0:#.#0E+00}", ydeu154);
            textBox43.Text = string.Format("{0:#.#0E+00}", ydsr90);
            textBox44.Text = string.Format("{0:#.#0E+00}", ydy90);
            textBox41.Text = string.Format("{0:#.#0E+00}", ydh3);

            textBox31.Text = string.Format("{0:#.#0E+00}", amSum);
            textBox29.Text = string.Format("{0:#.#0E+00}", cs7Sum);
            textBox27.Text = string.Format("{0:#.#0E+00}", cs4Sum);
            textBox15.Text = string.Format("{0:#.#0E+00}", euSum);
            textBox16.Text = string.Format("{0:#.#0E+00}", srSum);
            textBox17.Text = string.Format("{0:#.#0E+00}", ySum);
            textBox30.Text = string.Format("{0:#.#0E+00}", hSum);
            textBox14.Text = string.Format("{0:#.#0E+00}", sum);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var helper = new WordsChanger2("peredal.docx");

            var items = new Dictionary<string, string>
            {
                {"<CS7>", textBox35.Text },
                {"<CS4>", textBox40.Text },
                {"<EU54>", textBox45.Text },
                {"<SR9>", textBox43.Text },
                {"<Y9>", textBox44.Text },
                {"<AM41>", textBox46.Text },
                {"<H3>", textBox41.Text },
                {"<V>", textBox34.Text },
                {"<CD>", textBox33.Text },
                {"<PH>", textBox32.Text },
                {"<NUMBER>", textBox13.Text },
                {"<DATE>", dateTimePicker2.Value.ToString("«dd» MMMM yyyy г.") },
                {"<SAM41>", textBox31.Text },
                {"<SCS7>", textBox29.Text },
                {"<SCS4>", textBox27.Text },
                {"<SEU54>", textBox15.Text },
                {"<SSR9>", textBox16.Text },
                {"<SY90>", textBox17.Text },
                {"<SH3>", textBox30.Text },
                {"<FINISHSUM>", textBox14.Text },

            };
            helper.Process(items, chkShowPreview.Checked);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label71_Click(object sender, EventArgs e)
        {

        }

        private void textBox48_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox36_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
